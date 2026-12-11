using BobaShop.Domain.Enums;
using BobaShop.Persistence.Context;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BobaShop.WebAPI.Controllers;

[ApiController]
[Route("api/vouchers")]
public class VouchersController(ApplicationDbContext db) : ControllerBase
{
    [HttpGet("validate")]
    [AllowAnonymous]
    public async Task<IActionResult> Validate(
        [FromQuery] string? code,
        [FromQuery] decimal orderAmount,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(code))
            return BadRequest(new { message = "Vui lòng nhập mã giảm giá." });

        var normalizedCode = code.Trim().ToUpperInvariant();
        var voucher = await db.Vouchers
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.Code.ToUpper() == normalizedCode, ct);

        if (voucher is null)
            return NotFound(new { message = "Mã giảm giá không tồn tại." });

        if (!voucher.IsActive)
            return BadRequest(new { message = "Mã giảm giá hiện đang tạm ngưng." });

        if (voucher.ExpiryDate < DateTime.UtcNow)
            return BadRequest(new { message = "Mã giảm giá đã hết hạn sử dụng." });

        if (voucher.Quantity <= 0)
            return BadRequest(new { message = "Mã giảm giá đã hết lượt sử dụng." });

        if (orderAmount < voucher.MinOrderValue)
            return BadRequest(new { message = $"Đơn hàng tối thiểu {voucher.MinOrderValue:N0}đ mới áp dụng được mã này." });

        decimal discountAmount = voucher.DiscountType == DiscountType.Percent
            ? Math.Round(orderAmount * voucher.DiscountValue / 100m, 0)
            : voucher.DiscountValue;

        if (voucher.MaxDiscountAmount > 0 && discountAmount > voucher.MaxDiscountAmount)
            discountAmount = voucher.MaxDiscountAmount;

        discountAmount = Math.Min(orderAmount, Math.Max(0m, discountAmount));

        return Ok(new
        {
            voucherId = voucher.VoucherID,
            code = voucher.Code,
            discountType = voucher.DiscountType.ToString(),
            discountValue = voucher.DiscountValue,
            discountAmount,
            message = "Áp dụng mã giảm giá thành công."
        });
    }
}