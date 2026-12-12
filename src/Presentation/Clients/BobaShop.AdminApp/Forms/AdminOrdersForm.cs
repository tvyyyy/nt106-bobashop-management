using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using BobaShop.ClientNetworkLogic;
using BobaShop.ClientNetworkLogic.Helpers;
using Microsoft.AspNetCore.SignalR.Client;

namespace BobaShop.AdminApp.Forms.Orders
{
    public partial class AdminOrdersForm : Form
    {
        private static readonly HttpClient SharedHttp = new()
        {
            BaseAddress = new Uri("http://localhost:5227")
        };

        private sealed record AdminOrderItemDto(
            string ProductName,
            string Size,
            string Sugar,
            string Ice,
            string Toppings,
            string Note,
            int Quantity,
            decimal LineTotal);

        private sealed record AdminOrderDto(
            int OrderId,
            string CustomerName,
            string OrderType,
            string? TableName,
            string PaymentMethod,
            string PaymentStatus,
            string Status,
            decimal FinalAmount,
            DateTime CreatedAt,
            string? CancelReason = null,
            List<AdminOrderItemDto>? Items = null);

        private readonly string _accessToken;
        private HubConnection? _hubConnection;
        private List<AdminOrderDto> _allOrders = new();
        private AdminOrderDto? _selectedOrder;

        public AdminOrdersForm(string? accessToken = null)
        {
            _accessToken = accessToken ?? string.Empty;
            InitializeComponent();

            cboStatusFilter.SelectedIndex = 0;
            SetupStyling();
            SetupEvents();
        }

        private void SetupStyling()
        {
            pnlHeader.Paint += (_, e) =>
            {
                using var pen = new Pen(Color.FromArgb(228, 231, 236));
                e.Graphics.DrawLine(pen, 0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1);
            };

            pnlLeftTop.Paint += (_, e) =>
            {
                using var pen = new Pen(Color.FromArgb(235, 237, 242));
                e.Graphics.DrawLine(pen, 0, pnlLeftTop.Height - 1, pnlLeftTop.Width, pnlLeftTop.Height - 1);
            };

            lblItemsHeader.Paint += (_, e) =>
            {
                using var pen = new Pen(Color.FromArgb(232, 235, 240));
                e.Graphics.DrawLine(pen, 0, lblItemsHeader.Height - 1, lblItemsHeader.Width, lblItemsHeader.Height - 1);
            };

            ApplyCardBorder(pnlLeftCard, 12);
            ApplyCardBorder(pnlSummaryCard, 12);
            ApplyCardBorder(pnlItemsCard, 12);

            flpOrders.Padding = new Padding(0, 2, 0, 14);

            ApplyRoundRegion(lblStatusBadge, 14);
            ApplyRoundRegion(btnRefresh, 8);
            ApplyRoundRegion(btnAdvanceStatus, 10);
            ApplyRoundRegion(btnCancelOrder, 10);
        }

        private void SetupEvents()
        {
            btnRefresh.Click += async (_, _) => await LoadOrdersAsync();
            txtSearch.TextChanged += (_, _) => RenderOrderList();
            cboStatusFilter.SelectedIndexChanged += (_, _) => RenderOrderList();

            btnAdvanceStatus.Click += async (_, _) => await AdvanceOrderStatusAsync();
            btnCancelOrder.Click += async (_, _) => await CancelOrderWithReasonAsync();

            flpOrders.Resize += (_, _) =>
            {
                int targetW = Math.Max(220, flpOrders.ClientSize.Width - 20);
                foreach (Control c in flpOrders.Controls)
                    c.Width = targetW;
            };

            flpOrderItems.Resize += (_, _) =>
            {
                foreach (Control c in flpOrderItems.Controls)
                    c.Width = flpOrderItems.ClientSize.Width;
            };

            // Dùng Load để chạy được cả khi mở độc lập lẫn khi nhúng vào AdminMainForm
            Load += async (_, _) =>
            {
                var spacer = new Panel { Dock = DockStyle.Top, Height = 10, BackColor = Color.FromArgb(245, 246, 248) };
                pnlRightColumn.Controls.Add(spacer);
                pnlRightColumn.Controls.SetChildIndex(spacer, 1);

                ApplyRoundRegion(lblStatusBadge, 14);
                ApplyRoundRegion(btnRefresh, 8);
                ApplyRoundRegion(btnAdvanceStatus, 10);
                ApplyRoundRegion(btnCancelOrder, 10);

                await LoadOrdersAsync();
                await InitSignalRAsync();
            };

            FormClosing += async (_, _) =>
            {
                if (_hubConnection is not null)
                {
                    await _hubConnection.DisposeAsync();
                    _hubConnection = null;
                }
            };
        }

        private async Task InitSignalRAsync()
        {
            try
            {
                _hubConnection = new HubConnectionBuilder()
                    .WithUrl("http://localhost:5227/hubs/orders", options =>
                    {
                        var token = ResolveToken();
                        if (!string.IsNullOrWhiteSpace(token))
                        {
                            options.AccessTokenProvider = () => Task.FromResult<string?>(token);
                        }
                    })
                    .WithAutomaticReconnect()
                    .Build();

                _hubConnection.On<object>("OrderCreated", _ => RefreshFromSignalR());
                _hubConnection.On<object>("OrderStatusUpdated", _ => RefreshFromSignalR());
                _hubConnection.On<object>("NewOrderReceived", _ => RefreshFromSignalR());

                await _hubConnection.StartAsync();
            }
            catch
            {
                // Nếu WebAPI chưa chạy SignalR Hub thì vẫn thao tác bình thường qua nút Làm mới
            }
        }

        private void RefreshFromSignalR()
        {
            if (IsDisposed) return;
            if (InvokeRequired)
            {
                Invoke(new Action(() => _ = LoadOrdersAsync()));
            }
            else
            {
                _ = LoadOrdersAsync();
            }
        }

        private async Task LoadOrdersAsync()
        {
            btnRefresh.Enabled = false;
            try
            {
                using var req = new HttpRequestMessage(HttpMethod.Get, "/api/manager/orders");
                AttachAuthHeader(req);
                using var res = await SharedHttp.SendAsync(req);
                if (res.IsSuccessStatusCode)
                {
                    var body = await res.Content.ReadAsStringAsync();
                    var opts = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    _allOrders = JsonSerializer.Deserialize<List<AdminOrderDto>>(body, opts) ?? new();

                    RenderOrderList();
                    if (_allOrders.Count > 0)
                    {
                        SelectOrder(_selectedOrder is not null
                            ? _allOrders.FirstOrDefault(x => x.OrderId == _selectedOrder.OrderId) ?? _allOrders[0]
                            : _allOrders[0]);
                    }
                    return;
                }
            }
            catch
            {
                // Fallback sang dữ liệu mẫu khi chưa bật WebAPI
            }
            finally
            {
                btnRefresh.Enabled = true;
            }

            if (_allOrders.Count == 0)
            {
                _allOrders = GetMockAdminOrders();
            }
            RenderOrderList();
            if (_allOrders.Count > 0)
            {
                SelectOrder(_selectedOrder is not null
                    ? _allOrders.FirstOrDefault(x => x.OrderId == _selectedOrder.OrderId) ?? _allOrders[0]
                    : _allOrders[0]);
            }
        }

        private void RenderOrderList()
        {
            flpOrders.SuspendLayout();
            flpOrders.Controls.Clear();

            string kw = txtSearch.Text.Trim().TrimStart('#');
            string? statusFilter = cboStatusFilter.SelectedIndex switch
            {
                1 => "Pending",
                2 => "Preparing",
                3 => "Completed",
                4 => "Cancelled",
                _ => null
            };

            var query = _allOrders.AsEnumerable();
            if (!string.IsNullOrEmpty(statusFilter))
            {
                query = query.Where(o => o.Status.Equals(statusFilter, StringComparison.OrdinalIgnoreCase));
            }
            if (!string.IsNullOrEmpty(kw))
            {
                query = query.Where(o =>
                    o.OrderId.ToString().Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                    o.CustomerName.Contains(kw, StringComparison.OrdinalIgnoreCase));
            }

            int width = flpOrders.ClientSize.Width;
            foreach (var order in query)
            {
                flpOrders.Controls.Add(CreateOrderCard(order, width));
            }

            flpOrders.ResumeLayout(true);
        }

        private Panel CreateOrderCard(AdminOrderDto order, int width)
        {
            bool isSelected = _selectedOrder?.OrderId == order.OrderId;

            var card = new Panel
            {
                Size = new Size(Math.Max(220, width - 20), 82),
                BackColor = isSelected ? Color.FromArgb(232, 245, 224) : Color.White,
                Margin = new Padding(10, 14, 10, 0),
                Cursor = Cursors.Hand
            };

            ApplyRoundRegion(card, 8);
            card.Paint += (_, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = new Rectangle(0, 0, card.Width - 1, card.Height - 1);
                using var path = CreateRoundRect(rect, 8);
                using var pen = new Pen(isSelected ? Color.FromArgb(168, 208, 148) : Color.FromArgb(230, 233, 238), 1.2f);
                e.Graphics.DrawPath(pen, path);
            };

            var localTime = order.CreatedAt.Kind == DateTimeKind.Utc ? order.CreatedAt.ToLocalTime() : order.CreatedAt;

            var lblId = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(28, 32, 36),
                Text = $"#{order.OrderId} • {order.CustomerName}",
                Location = new Point(14, 14)
            };

            var lblDate = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(95, 100, 108),
                Text = $"{localTime:dd/MM/yyyy HH:mm}",
                Location = new Point(14, 46)
            };

            var (stText, stBg, stFg) = GetStatusStyle(order.Status);
            var lblBadge = new Label
            {
                AutoSize = false,
                Size = new Size(134, 24),
                BackColor = stBg,
                ForeColor = stFg,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Text = stText,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(card.Width - 146, 12),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            ApplyRoundRegion(lblBadge, 12);

            var lblPrice = new Label
            {
                AutoSize = false,
                Size = new Size(134, 22),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(28, 32, 36),
                Text = Formatter.Currency(order.FinalAmount),
                TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(card.Width - 146, 45),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            void Pick(object? _, EventArgs __) => SelectOrder(order);
            card.Click += Pick;
            foreach (Control c in new Control[] { lblId, lblDate, lblBadge, lblPrice })
            {
                c.Click += Pick;
                card.Controls.Add(c);
            }

            return card;
        }

        private void SelectOrder(AdminOrderDto order)
        {
            _selectedOrder = order;
            RenderOrderList();

            var localTime = order.CreatedAt.Kind == DateTimeKind.Utc ? order.CreatedAt.ToLocalTime() : order.CreatedAt;
            var (stText, stBg, stFg) = GetStatusStyle(order.Status);

            lblOrderIdValue.Text = $"#{order.OrderId}";
            lblCustomerValue.Text = order.CustomerName;
            lblDateValue.Text = $"{localTime:dd/MM/yyyy HH:mm}";
            lblTotalValue.Text = Formatter.Currency(order.FinalAmount);

            lblStatusBadge.Text = stText;
            lblStatusBadge.BackColor = stBg;
            lblStatusBadge.ForeColor = stFg;
            ApplyRoundRegion(lblStatusBadge, 14);

            string typeStr = order.OrderType.Equals("DineIn", StringComparison.OrdinalIgnoreCase)
                ? $"Dùng tại quán ({order.TableName ?? "Chưa xếp bàn"})"
                : "Mang đi";
            string payStr = order.PaymentStatus.Equals("Paid", StringComparison.OrdinalIgnoreCase)
                ? "Đã thanh toán"
                : "Chưa thanh toán";

            lblOrderMeta.Text = $"Hình thức: {typeStr}   •   Thanh toán: {order.PaymentMethod} ({payStr})" +
                                (string.IsNullOrWhiteSpace(order.CancelReason) ? "" : $"   •   Lý do hủy: {order.CancelReason}");

            flpOrderItems.SuspendLayout();
            flpOrderItems.Controls.Clear();
            int itemW = flpOrderItems.ClientSize.Width;

            foreach (var item in order.Items ?? new List<AdminOrderItemDto>())
            {
                flpOrderItems.Controls.Add(CreateDrinkRow(item, itemW));
            }
            flpOrderItems.ResumeLayout(true);

            switch (order.Status.Trim().ToLowerInvariant())
            {
                case "pending":
                    btnAdvanceStatus.Enabled = true;
                    btnAdvanceStatus.Text = "✔   Xác nhận & Pha chế";
                    btnAdvanceStatus.BackColor = Color.FromArgb(46, 125, 50);
                    btnCancelOrder.Enabled = true;
                    btnCancelOrder.BackColor = Color.FromArgb(235, 87, 78);
                    break;

                case "preparing":
                    btnAdvanceStatus.Enabled = true;
                    btnAdvanceStatus.Text = "✔   Hoàn thành đơn";
                    btnAdvanceStatus.BackColor = Color.FromArgb(25, 118, 210);
                    btnCancelOrder.Enabled = true;
                    btnCancelOrder.BackColor = Color.FromArgb(235, 87, 78);
                    break;

                default:
                    btnAdvanceStatus.Enabled = false;
                    btnAdvanceStatus.Text = order.Status.Equals("Completed", StringComparison.OrdinalIgnoreCase)
                        ? "✔   Đơn đã hoàn thành"
                        : "✕   Đơn đã hủy";
                    btnAdvanceStatus.BackColor = Color.FromArgb(195, 198, 205);
                    btnCancelOrder.Enabled = false;
                    btnCancelOrder.BackColor = Color.FromArgb(215, 218, 224);
                    break;
            }
        }

        private Panel CreateDrinkRow(AdminOrderItemDto item, int width)
        {
            var row = new Panel
            {
                Size = new Size(width, 96),
                BackColor = Color.White,
                Margin = Padding.Empty
            };

            row.Paint += (_, e) =>
            {
                using var pen = new Pen(Color.FromArgb(235, 237, 240));
                e.Graphics.DrawLine(pen, 0, row.Height - 1, row.Width, row.Height - 1);
            };

            var lblName = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(28, 32, 36),
                Text = item.ProductName,
                Location = new Point(20, 12)
            };

            var lblDetail = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9.2F),
                ForeColor = Color.FromArgb(95, 100, 108),
                Text = $"Size: {item.Size}  |  Đường: {item.Sugar}  |  Đá: {item.Ice}  •  Topping: {item.Toppings}\n" +
                       $"Ghi chú: {item.Note}",
                Location = new Point(20, 38)
            };

            var lblPrice = new Label
            {
                AutoSize = false,
                Size = new Size(110, 24),
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(28, 32, 36),
                Text = Formatter.Currency(item.LineTotal),
                TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(width - 130, 14),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            var lblQty = new Label
            {
                AutoSize = false,
                Size = new Size(45, 24),
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(60, 65, 72),
                Text = $"x{item.Quantity}",
                TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(width - 180, 14),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            row.Controls.Add(lblName);
            row.Controls.Add(lblDetail);
            row.Controls.Add(lblQty);
            row.Controls.Add(lblPrice);
            return row;
        }

        private async Task AdvanceOrderStatusAsync()
        {
            if (_selectedOrder is null) return;

            string nextStatus = _selectedOrder.Status.Equals("Pending", StringComparison.OrdinalIgnoreCase)
                ? "Preparing"
                : "Completed";

            try
            {
                using var req = new HttpRequestMessage(HttpMethod.Patch, $"/api/manager/orders/{_selectedOrder.OrderId}/status")
                {
                    Content = new StringContent(JsonSerializer.Serialize(new { status = nextStatus }), Encoding.UTF8, "application/json")
                };
                AttachAuthHeader(req);
                using var res = await SharedHttp.SendAsync(req);
                if (res.IsSuccessStatusCode)
                {
                    await LoadOrdersAsync();
                    return;
                }
            }
            catch { }

            int idx = _allOrders.FindIndex(x => x.OrderId == _selectedOrder.OrderId);
            if (idx >= 0)
            {
                _allOrders[idx] = _allOrders[idx] with { Status = nextStatus };
                SelectOrder(_allOrders[idx]);
            }
        }

        private async Task CancelOrderWithReasonAsync()
        {
            if (_selectedOrder is null) return;

            string? reason = PromptCancelReason(_selectedOrder.OrderId);
            if (reason is null) return;

            try
            {
                using var req = new HttpRequestMessage(HttpMethod.Patch, $"/api/manager/orders/{_selectedOrder.OrderId}/cancel")
                {
                    Content = new StringContent(JsonSerializer.Serialize(new { reason }), Encoding.UTF8, "application/json")
                };
                AttachAuthHeader(req);
                using var res = await SharedHttp.SendAsync(req);
                if (res.IsSuccessStatusCode)
                {
                    await LoadOrdersAsync();
                    return;
                }
            }
            catch { }

            int idx = _allOrders.FindIndex(x => x.OrderId == _selectedOrder.OrderId);
            if (idx >= 0)
            {
                _allOrders[idx] = _allOrders[idx] with { Status = "Cancelled", CancelReason = reason };
                SelectOrder(_allOrders[idx]);
            }
        }

        private static string? PromptCancelReason(int orderId)
        {
            using var dlg = new Form
            {
                Text = $"Hủy đơn hàng #{orderId}",
                ClientSize = new Size(400, 175),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.White
            };

            var lbl = new Label
            {
                Text = "Nhập lý do hủy đơn (bắt buộc):",
                Location = new Point(18, 16),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.8F)
            };

            var txt = new TextBox
            {
                Location = new Point(18, 44),
                Size = new Size(364, 56),
                Multiline = true,
                Font = new Font("Segoe UI", 9.8F),
                Text = "Hết nguyên liệu / Khách yêu cầu hủy"
            };

            var btnOk = new Button
            {
                Text = "Xác nhận hủy",
                DialogResult = DialogResult.OK,
                Location = new Point(252, 118),
                Size = new Size(130, 36),
                BackColor = Color.FromArgb(235, 87, 78),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };
            btnOk.FlatAppearance.BorderSize = 0;

            var btnClose = new Button
            {
                Text = "Đóng",
                DialogResult = DialogResult.Cancel,
                Location = new Point(152, 118),
                Size = new Size(90, 36),
                FlatStyle = FlatStyle.Flat
            };

            dlg.Controls.AddRange(new Control[] { lbl, txt, btnOk, btnClose });
            dlg.AcceptButton = btnOk;
            dlg.CancelButton = btnClose;

            return dlg.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(txt.Text)
                ? txt.Text.Trim()
                : null;
        }

        private static (string Text, Color Bg, Color Fg) GetStatusStyle(string status) =>
            status.Trim().ToLowerInvariant() switch
            {
                "pending" => ("Chờ xác nhận", Color.FromArgb(254, 243, 199), Color.FromArgb(146, 64, 14)),
                "preparing" => ("Đang pha chế", Color.FromArgb(224, 240, 212), Color.FromArgb(46, 102, 34)),
                "completed" => ("Đã giao", Color.FromArgb(220, 242, 212), Color.FromArgb(34, 104, 34)),
                "cancelled" => ("Đã hủy", Color.FromArgb(254, 226, 226), Color.FromArgb(185, 28, 28)),
                _ => (status, Color.FromArgb(235, 235, 235), Color.FromArgb(60, 60, 60))
            };

        private static List<AdminOrderDto> GetMockAdminOrders() => new()
        {
            new(1048, "Nguyễn Minh Anh", "DineIn", "Bàn 04", "Tiền mặt", "Unpaid", "Pending", 95000m,
                new DateTime(2026, 12, 12, 10, 45, 0), null,
                new List<AdminOrderItemDto>
                {
                    new("Trà Sữa Trân Châu Đường Đen", "L", "70%", "70%", "Trân châu đen, Pudding", "Ít ngọt", 1, 55000m),
                    new("Trà Đào Cam Sả", "M", "50%", "100%", "Thạch đào", "Không có", 1, 40000m)
                }),
            new(1047, "Trần Quốc Bảo", "TakeAway", null, "Chuyển khoản", "Paid", "Preparing", 72000m,
                new DateTime(2026, 12, 12, 10, 32, 0), null,
                new List<AdminOrderItemDto>
                {
                    new("Trà Ô Long Nhài Sữa", "L", "50%", "70%", "Trân châu trắng", "Đá riêng", 1, 72000m)
                }),
            new(1046, "Lê Thị Thu Hà", "TakeAway", null, "Tiền mặt", "Paid", "Completed", 110000m,
                new DateTime(2026, 12, 12, 9, 50, 0), null,
                new List<AdminOrderItemDto>
                {
                    new("Hồng Trà Kem Cheese", "L", "70%", "50%", "Kem cheese", "Không có", 2, 110000m)
                })
        };

        private static void ApplyCardBorder(Panel panel, int radius)
        {
            panel.Paint += (_, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
                using var path = CreateRoundRect(rect, radius);
                using var pen = new Pen(Color.FromArgb(226, 229, 235), 1.2f);
                g.DrawPath(pen, path);
            };
        }

        private static void ApplyRoundRegion(Control control, int radius)
        {
            void Update()
            {
                if (control.Width <= 0 || control.Height <= 0) return;
                using var path = CreateRoundRect(new Rectangle(0, 0, control.Width, control.Height), radius);
                control.Region = new Region(path);
            }
            Update();
            control.Resize += (_, _) => Update();
        }

        private static GraphicsPath CreateRoundRect(Rectangle bounds, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private string? ResolveToken()
        {
            if (!string.IsNullOrWhiteSpace(_accessToken)) return _accessToken;
            var current = SessionManager.Current;
            return current.GetType().GetProperty("Token")?.GetValue(current) as string
                ?? current.GetType().GetProperty("AccessToken")?.GetValue(current) as string;
        }

        private void AttachAuthHeader(HttpRequestMessage request)
        {
            var token = ResolveToken();
            if (!string.IsNullOrWhiteSpace(token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
        }
    }
}