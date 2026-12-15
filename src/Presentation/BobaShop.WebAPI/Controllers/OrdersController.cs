using System.Security.Claims;
using BobaShop.Domain.Entities;
using BobaShop.Domain.Enums;
using BobaShop.Persistence.Context;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BobaShop.WebAPI.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize]
public class OrdersController(ApplicationDbContext db) : ControllerBase
{
    public sealed record CreateOrderItemDto(
        int ProductId,
        int Quantity,
        string? Size,
        string? SugarLevel,
        string? IceLevel,
        string? Note,
        List<string>? ToppingNames
    );

    public sealed record CreateOrderRequest(
        string? OrderType,
        string? PaymentMethod,
        string? VoucherCode,
        string? Note,
        int? TableId,
        List<CreateOrderItemDto> Items
    );

    public sealed record UpdateOrderStatusRequest(string Status);

    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request, CancellationToken ct)
    {
        if (request.Items is null || request.Items.Count == 0)
            return BadRequest(new { message = "Đơn hàng phải có ít nhất 1 món." });

        var userId = GetCurrentUserId();
        if (userId is null)
            return Unauthorized(new { message = "Phiên đăng nhập không hợp lệ. Vui lòng đăng nhập lại." });

        // Lấy danh sách sản phẩm và topping từ DB để chốt giá chính xác
        var productIds = request.Items.Select(i => i.ProductId).Distinct().ToList();
        var products = await db.Products
            .Where(p => productIds.Contains(p.ProductID))
            .ToDictionaryAsync(p => p.ProductID, ct);

        var allToppingNames = request.Items
            .Where(i => i.ToppingNames != null)
            .SelectMany(i => i.ToppingNames!)
            .Where(n => !string.IsNullOrWhiteSpace(n))
            .Select(n => n.Trim().ToLower())
            .Distinct()
            .ToList();

        var toppings = allToppingNames.Count > 0
            ? await db.Toppings
                .Where(t => allToppingNames.Contains(t.ToppingName.ToLower()))
                .ToListAsync(ct)
            : new List<Topping>();

        var orderDetails = new List<OrderDetail>();
        decimal totalAmount = 0m;

        foreach (var item in request.Items)
        {
            if (item.Quantity <= 0)
                return BadRequest(new { message = "Số lượng món phải lớn hơn 0." });

            if (!products.TryGetValue(item.ProductId, out var product))
                return BadRequest(new { message = $"Không tìm thấy sản phẩm ID={item.ProductId}." });

            if (!product.IsAvailable)
                return BadRequest(new { message = $"Món '{product.ProductName}' hiện đã hết hàng." });

            var size = ParseDrinkSize(item.Size);
            var sugar = ParseSugarLevel(item.SugarLevel);
            var ice = ParseIceLevel(item.IceLevel);

            // Phụ thu size (S: +0, M: +5.000, L: +10.000 — điều chỉnh nếu quán tính đồng giá)
            decimal sizeUpcharge = size switch
            {
                DrinkSize.M => 5000m,
                DrinkSize.L => 10000m,
                _ => 0m
            };

            decimal unitPrice = product.Price + sizeUpcharge;

            var detailToppings = new List<OrderDetailTopping>();
            decimal toppingUnitTotal = 0m;

            if (item.ToppingNames != null)
            {
                foreach (var rawName in item.ToppingNames.Where(n => !string.IsNullOrWhiteSpace(n)))
                {
                    var matched = toppings.FirstOrDefault(t =>
                        string.Equals(t.ToppingName.Trim(), rawName.Trim(), StringComparison.OrdinalIgnoreCase));

                    if (matched != null)
                    {
                        detailToppings.Add(new OrderDetailTopping
                        {
                            ToppingID = matched.ToppingID,
                            Price = matched.Price
                        });
                        toppingUnitTotal += matched.Price;
                    }
                }
            }

            // Ghép ghi chú chung của đơn (nếu có) vào món đầu tiên nếu món chưa có ghi chú
            var itemNote = string.IsNullOrWhiteSpace(item.Note) ? null : item.Note.Trim();
            if (orderDetails.Count == 0 && !string.IsNullOrWhiteSpace(request.Note))
            {
                var orderNote = $"[Đơn: {request.Note.Trim()}]";
                itemNote = string.IsNullOrWhiteSpace(itemNote) ? orderNote : $"{itemNote} {orderNote}";
            }

            orderDetails.Add(new OrderDetail
            {
                ProductID = product.ProductID,
                Quantity = item.Quantity,
                Size = size,
                SugarLevel = sugar,
                IceLevel = ice,
                Note = itemNote,
                UnitPrice = unitPrice,
                OrderDetailToppings = detailToppings
            });

            totalAmount += (unitPrice + toppingUnitTotal) * item.Quantity;
        }

        // Xử lý Voucher nếu có
        Voucher? appliedVoucher = null;
        decimal discountAmount = 0m;

        if (!string.IsNullOrWhiteSpace(request.VoucherCode))
        {
            var code = request.VoucherCode.Trim().ToUpperInvariant();
            appliedVoucher = await db.Vouchers.FirstOrDefaultAsync(v => v.Code.ToUpper() == code, ct);

            if (appliedVoucher is null)
                return BadRequest(new { message = "Mã giảm giá không tồn tại." });
            if (!appliedVoucher.IsActive || appliedVoucher.ExpiryDate < DateTime.UtcNow || appliedVoucher.Quantity <= 0)
                return BadRequest(new { message = "Mã giảm giá đã hết hạn hoặc hết lượt sử dụng." });
            if (totalAmount < appliedVoucher.MinOrderValue)
                return BadRequest(new { message = $"Đơn tối thiểu {appliedVoucher.MinOrderValue:N0}đ mới áp dụng được mã này." });

            discountAmount = appliedVoucher.DiscountType == DiscountType.Percent
                ? Math.Round(totalAmount * appliedVoucher.DiscountValue / 100m, 0)
                : appliedVoucher.DiscountValue;

            if (appliedVoucher.MaxDiscountAmount > 0 && discountAmount > appliedVoucher.MaxDiscountAmount)
                discountAmount = appliedVoucher.MaxDiscountAmount;

            discountAmount = Math.Min(totalAmount, Math.Max(0m, discountAmount));
            appliedVoucher.Quantity -= 1;
        }

        var order = new Order
        {
            UserID = userId.Value,
            VoucherID = appliedVoucher?.VoucherID,
            TableID = request.TableId,
            OrderType = ParseOrderType(request.OrderType),
            PaymentMethod = ParsePaymentMethod(request.PaymentMethod),
            PaymentStatus = PaymentStatus.Unpaid,
            Status = OrderStatus.Pending,
            TotalAmount = totalAmount,
            DiscountAmount = discountAmount,
            FinalAmount = Math.Max(0m, totalAmount - discountAmount),
            CreatedAt = DateTime.UtcNow,
            OrderDetails = orderDetails
        };

        if (appliedVoucher != null)
        {
            order.VoucherRedemptions.Add(new VoucherRedemption
            {
                VoucherID = appliedVoucher.VoucherID,
                UserID = userId.Value,
                RedeemedAt = DateTime.UtcNow
            });
        }

        db.Orders.Add(order);
        await db.SaveChangesAsync(ct);

        return StatusCode(StatusCodes.Status201Created, new
        {
            orderId = order.OrderID,
            totalAmount = order.TotalAmount,
            discountAmount = order.DiscountAmount,
            finalAmount = order.FinalAmount,
            status = order.Status.ToString(),
            message = "Đặt đơn thành công."
        });
    }

    [HttpGet("my")]
    public async Task<IActionResult> GetMyOrders(CancellationToken ct)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
            return Unauthorized(new { message = "Phiên đăng nhập không hợp lệ." });

        var orders = await db.Orders
            .AsNoTracking()
            .Where(o => o.UserID == userId.Value)
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new
            {
                o.OrderID,
                orderType = o.OrderType.ToString(),
                paymentMethod = o.PaymentMethod.ToString(),
                paymentStatus = o.PaymentStatus.ToString(),
                status = o.Status.ToString(),
                o.TotalAmount,
                o.DiscountAmount,
                o.FinalAmount,
                o.CreatedAt
            })
            .ToListAsync(ct);

        return Ok(orders);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllOrders([FromQuery] string? status, CancellationToken ct)
    {
        var query = db.Orders.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(status) &&
            !string.Equals(status, "All", StringComparison.OrdinalIgnoreCase) &&
            Enum.TryParse<OrderStatus>(status.Trim(), true, out var parsedStatus))
        {
            query = query.Where(o => o.Status == parsedStatus);
        }

        var orders = await query
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new
            {
                orderId = o.OrderID,
                customerName = o.User != null ? o.User.FullName : $"Khách #{o.UserID}",
                customerPhone = o.User != null ? o.User.Phone : "",
                orderType = o.OrderType.ToString(),
                paymentMethod = o.PaymentMethod.ToString(),
                paymentStatus = o.PaymentStatus.ToString(),
                status = o.Status.ToString(),
                totalAmount = o.TotalAmount,
                discountAmount = o.DiscountAmount,
                finalAmount = o.FinalAmount,
                createdAt = o.CreatedAt,
                items = o.OrderDetails.Select(d => new
                {
                    productName = d.Product != null ? d.Product.ProductName : $"SP #{d.ProductID}",
                    quantity = d.Quantity,
                    size = d.Size.ToString(),
                    sugarLevel = d.SugarLevel.ToString(),
                    iceLevel = d.IceLevel.ToString(),
                    unitPrice = d.UnitPrice,
                    note = d.Note,
                    toppings = d.OrderDetailToppings.Select(t => new
                    {
                        toppingName = t.Topping != null ? t.Topping.ToppingName : $"Topping #{t.ToppingID}",
                        price = t.Price
                    }).ToList()
                }).ToList()
            })
            .ToListAsync(ct);

        return Ok(orders);
    }

    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateOrderStatus(
        int id,
        [FromBody] UpdateOrderStatusRequest request,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Status) ||
            !Enum.TryParse<OrderStatus>(request.Status.Trim(), true, out var newStatus))
        {
            return BadRequest(new { message = "Trạng thái đơn hàng không hợp lệ." });
        }

        var order = await db.Orders.FirstOrDefaultAsync(o => o.OrderID == id, ct);
        if (order is null)
            return NotFound(new { message = $"Không tìm thấy đơn hàng #{id}." });

        if (order.Status == OrderStatus.Completed || order.Status == OrderStatus.Cancelled)
            return BadRequest(new { message = "Đơn hàng đã kết thúc, không thể thay đổi trạng thái." });

        order.Status = newStatus;

        if (newStatus == OrderStatus.Completed && order.PaymentMethod == PaymentMethod.Cash)
        {
            order.PaymentStatus = PaymentStatus.Paid;
        }

        await db.SaveChangesAsync(ct);

        return Ok(new
        {
            orderId = order.OrderID,
            status = order.Status.ToString(),
            paymentStatus = order.PaymentStatus.ToString(),
            message = $"Đã cập nhật đơn #{id} sang trạng thái {order.Status}."
        });
    }

    private int? GetCurrentUserId()
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier)
               ?? User.FindFirstValue("sub")
               ?? User.FindFirstValue("userId")
               ?? User.FindFirstValue("UserID");

        return int.TryParse(raw, out var id) ? id : null;
    }

    private static OrderType ParseOrderType(string? value) =>
        value?.Trim().ToLowerInvariant() switch
        {
            "dinein" or "tại quán" => OrderType.DineIn,
            _ => OrderType.Takeaway
        };

    private static PaymentMethod ParsePaymentMethod(string? value) =>
        value?.Trim().ToLowerInvariant() switch
        {
            "payos" or "chuyển khoản" or "qr" => PaymentMethod.PayOS,
            _ => PaymentMethod.Cash
        };

    private static DrinkSize ParseDrinkSize(string? value)
    {
        var s = value?.Trim().ToUpperInvariant() ?? "";
        if (s.Contains('L')) return DrinkSize.L;
        if (s.Contains('M')) return DrinkSize.M;
        return DrinkSize.S;
    }

    private static SugarLevel ParseSugarLevel(string? value)
    {
        var s = value?.Trim().ToLowerInvariant() ?? "";
        if (s.Contains("0%") || s == "percent0" || s.Contains("không")) return SugarLevel.Percent0;
        if (s.Contains("30%") || s == "percent30") return SugarLevel.Percent30;
        if (s.Contains("50%") || s == "percent50") return SugarLevel.Percent50;
        if (s.Contains("70%") || s == "percent70") return SugarLevel.Percent70;
        return SugarLevel.Percent100;
    }

    private static IceLevel ParseIceLevel(string? value)
    {
        var s = value?.Trim().ToLowerInvariant() ?? "";
        if (s.Contains("noice") || s.Contains("không")) return IceLevel.NoIce;
        if (s.Contains("less") || s.Contains("ít")) return IceLevel.Less;
        if (s.Contains("extra") || s.Contains("nhiều")) return IceLevel.Extra;
        return IceLevel.Normal;
    }
}