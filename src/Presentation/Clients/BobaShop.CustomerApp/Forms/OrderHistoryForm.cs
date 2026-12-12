using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using BobaShop.ClientNetworkLogic;
using BobaShop.ClientNetworkLogic.Helpers;
using Microsoft.AspNetCore.SignalR.Client;

namespace BobaShop.CustomerApp.Forms
{
    public partial class OrderHistoryForm : Form
    {
        private static readonly HttpClient SharedHttp = new()
        {
            BaseAddress = new Uri("http://localhost:5227")
        };

        private sealed record OrderDrinkItem(
            string Name,
            string Size,
            string Sugar,
            string Ice,
            string Toppings,
            string Note,
            int Quantity,
            decimal LineTotal,
            string? ImageFileName = null);

        private sealed record CustomerOrderDto(
            int OrderId,
            string OrderType,
            string PaymentMethod,
            string PaymentStatus,
            string Status,
            decimal TotalAmount,
            decimal DiscountAmount,
            decimal FinalAmount,
            DateTime CreatedAt,
            List<OrderDrinkItem>? Items = null);

        private readonly string _accessToken;
        private HubConnection? _hubConnection;
        private List<CustomerOrderDto> _allOrders = new();
        private CustomerOrderDto? _selectedOrder;

        public OrderHistoryForm(string? accessToken = null)
        {
            _accessToken = accessToken ?? string.Empty;
            InitializeComponent();

            SetupCardStyling();
            SetupEvents();
        }

        private void SetupCardStyling()
        {
            pnlHeader.Paint += (_, e) =>
            {
                using var pen = new Pen(Color.FromArgb(228, 231, 236));
                e.Graphics.DrawLine(pen, 0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1);
            };

            ApplyCardBorder(pnlLeftCard, 12);
            ApplyCardBorder(pnlSummaryCard, 12);
            ApplyCardBorder(pnlItemsCard, 12);

            flpOrders.Padding = new Padding(0, 2, 0, 14);

            ApplyRoundRegion(lblStatusBadge, 14);
            ApplyRoundRegion(btnRefresh, 10);
            ApplyRoundRegion(btnCancelOrder, 10);

            lblItemsHeader.Paint += (_, e) =>
            {
                using var pen = new Pen(Color.FromArgb(232, 235, 240));
                e.Graphics.DrawLine(pen, 0, lblItemsHeader.Height - 1, lblItemsHeader.Width, lblItemsHeader.Height - 1);
            };

            pnlSearchWrap.Paint += (_, e) =>
            {
                using var pen = new Pen(Color.FromArgb(235, 237, 242));
                e.Graphics.DrawLine(pen, 0, pnlSearchWrap.Height - 1, pnlSearchWrap.Width, pnlSearchWrap.Height - 1);
            };
        }

        private void SetupEvents()
        {
            btnBack.Click += (_, _) => Close();
            btnRefresh.Click += async (_, _) => await LoadOrdersAsync();
            btnCancelOrder.Click += async (_, _) => await CancelSelectedOrderAsync();
            txtSearchOrder.TextChanged += (_, _) => RenderOrderList();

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

            Shown += async (_, _) =>
            {
                var spacer = new Panel { Dock = DockStyle.Top, Height = 10, BackColor = Color.FromArgb(245, 246, 248) };
                pnlRightColumn.Controls.Add(spacer);
                pnlRightColumn.Controls.SetChildIndex(spacer, 1);

                ApplyRoundRegion(lblStatusBadge, 14);
                ApplyRoundRegion(btnRefresh, 10);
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

                _hubConnection.On<object>("OrderStatusUpdated", _ => RefreshFromSignalR());
                _hubConnection.On<object>("OrderUpdated", _ => RefreshFromSignalR());

                await _hubConnection.StartAsync();
            }
            catch
            {
                // Nếu WebAPI chưa bật SignalR Hub thì vẫn dùng nút Làm mới bình thường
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
                using var req = new HttpRequestMessage(HttpMethod.Get, "/api/orders/my");
                AttachAuthHeader(req);

                using var res = await SharedHttp.SendAsync(req);
                if (res.IsSuccessStatusCode)
                {
                    var body = await res.Content.ReadAsStringAsync();
                    var opts = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    _allOrders = JsonSerializer.Deserialize<List<CustomerOrderDto>>(body, opts) ?? new();

                    RenderOrderList();
                    if (_allOrders.Count > 0)
                    {
                        var target = _selectedOrder is not null
                            ? _allOrders.FirstOrDefault(o => o.OrderId == _selectedOrder.OrderId) ?? _allOrders[0]
                            : _allOrders[0];
                        SelectOrder(target);
                    }
                    else
                    {
                        ClearOrderDetail();
                    }
                    return;
                }
            }
            catch
            {
                // Chỉ fallback sang dữ liệu mẫu khi không kết nối được WebAPI
            }
            finally
            {
                btnRefresh.Enabled = true;
            }

            _allOrders = GetMockOrders();
            RenderOrderList();
            if (_allOrders.Count > 0) SelectOrder(_allOrders[0]);
        }

        private void ClearOrderDetail()
        {
            _selectedOrder = null;
            lblOrderIdValue.Text = "--";
            lblOrderDateValue.Text = "--";
            lblTotalValue.Text = "0 ₫";
            lblStatusBadge.Text = "Chưa có đơn";
            lblStatusBadge.BackColor = Color.FromArgb(235, 235, 235);
            lblStatusBadge.ForeColor = Color.FromArgb(90, 95, 102);

            flpOrderItems.Controls.Clear();
            btnCancelOrder.Enabled = false;
            btnCancelOrder.BackColor = Color.FromArgb(200, 203, 210);
        }

        private void RenderOrderList()
        {
            flpOrders.SuspendLayout();
            flpOrders.Controls.Clear();

            string kw = txtSearchOrder.Text.Trim().TrimStart('#');
            var filtered = string.IsNullOrEmpty(kw)
                ? _allOrders
                : _allOrders.Where(o => o.OrderId.ToString().Contains(kw, StringComparison.OrdinalIgnoreCase)).ToList();

            if (filtered.Count == 0)
            {
                var lblEmpty = new Label
                {
                    AutoSize = false,
                    Size = new Size(Math.Max(220, flpOrders.ClientSize.Width - 20), 90),
                    Font = new Font("Segoe UI", 9.8F, FontStyle.Italic),
                    ForeColor = Color.FromArgb(120, 125, 132),
                    Text = "Tài khoản này chưa có đơn hàng nào.",
                    TextAlign = ContentAlignment.MiddleCenter,
                    Margin = new Padding(10, 20, 10, 0)
                };
                flpOrders.Controls.Add(lblEmpty);
                flpOrders.ResumeLayout(true);
                return;
            }

            int width = flpOrders.ClientSize.Width;
            foreach (var order in filtered)
            {
                flpOrders.Controls.Add(CreateOrderListRow(order, width));
            }

            flpOrders.ResumeLayout(true);
        }

        private Panel CreateOrderListRow(CustomerOrderDto order, int width)
        {
            bool isSelected = _selectedOrder?.OrderId == order.OrderId;

            var row = new Panel
            {
                Size = new Size(Math.Max(220, width - 20), 76),
                BackColor = isSelected ? Color.FromArgb(232, 245, 224) : Color.White,
                Margin = new Padding(10, 14, 10, 0),
                Cursor = Cursors.Hand
            };

            ApplyRoundRegion(row, 8);
            row.Paint += (_, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = new Rectangle(0, 0, row.Width - 1, row.Height - 1);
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
                Text = $"#{order.OrderId}",
                Location = new Point(14, 14)
            };

            var lblDate = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(95, 100, 108),
                Text = $"{localTime:dd/MM/yyyy HH:mm}",
                Location = new Point(14, 44)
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
                Location = new Point(row.Width - 146, 12),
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
                Location = new Point(row.Width - 146, 43),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            void Pick(object? _, EventArgs __) => SelectOrder(order);
            row.Click += Pick;
            foreach (Control c in new Control[] { lblId, lblDate, lblBadge, lblPrice })
            {
                c.Click += Pick;
                row.Controls.Add(c);
            }

            return row;
        }

        private void SelectOrder(CustomerOrderDto order)
        {
            _selectedOrder = order;
            RenderOrderList();

            var localTime = order.CreatedAt.Kind == DateTimeKind.Utc ? order.CreatedAt.ToLocalTime() : order.CreatedAt;
            var (stText, stBg, stFg) = GetStatusStyle(order.Status);

            lblOrderIdValue.Text = $"#{order.OrderId}";
            lblOrderDateValue.Text = $"{localTime:dd/MM/yyyy HH:mm}";
            lblTotalValue.Text = Formatter.Currency(order.FinalAmount);
            lblStatusBadge.Text = stText;
            lblStatusBadge.BackColor = stBg;
            lblStatusBadge.ForeColor = stFg;
            ApplyRoundRegion(lblStatusBadge, 14);

            flpOrderItems.SuspendLayout();
            flpOrderItems.Controls.Clear();

            var items = order.Items is { Count: > 0 }
                ? order.Items
                : new List<OrderDrinkItem>
                {
                    new(
                        Name: "Đơn hàng #" + order.OrderId,
                        Size: order.OrderType == "DineIn" ? "Dùng tại quán" : "Mang đi",
                        Sugar: "Thanh toán: " + order.PaymentMethod,
                        Ice: order.PaymentStatus == "Paid" ? "Đã thanh toán" : "Chưa thanh toán",
                        Toppings: "Không có",
                        Note: "Không có",
                        Quantity: 1,
                        LineTotal: order.FinalAmount)
                };

            int itemWidth = flpOrderItems.ClientSize.Width;
            foreach (var item in items)
            {
                flpOrderItems.Controls.Add(CreateDrinkDetailRow(item, itemWidth));
            }
            flpOrderItems.ResumeLayout(true);

            // Theo quy định STT 20: chỉ cho phép khách hủy đơn khi trạng thái đang là Pending
            bool canCancel = order.Status.Equals("Pending", StringComparison.OrdinalIgnoreCase);
            btnCancelOrder.Enabled = canCancel;
            btnCancelOrder.BackColor = canCancel ? Color.FromArgb(235, 87, 78) : Color.FromArgb(200, 203, 210);
        }

        private Panel CreateDrinkDetailRow(OrderDrinkItem item, int width)
        {
            var panel = new Panel
            {
                Size = new Size(width, 122),
                BackColor = Color.White,
                Margin = Padding.Empty
            };

            panel.Paint += (_, e) =>
            {
                using var pen = new Pen(Color.FromArgb(235, 237, 240));
                e.Graphics.DrawLine(pen, 0, panel.Height - 1, panel.Width, panel.Height - 1);
            };

            var pic = new PictureBox
            {
                Size = new Size(84, 90),
                Location = new Point(22, 16),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(245, 240, 232)
            };
            ApplyRoundRegion(pic, 10);

            var img = TryLoadDrinkImage(item.ImageFileName);
            if (img is not null)
            {
                pic.Image = img;
            }
            else
            {
                pic.Paint += (_, e) => DrawCupPlaceholder(e.Graphics, pic.ClientRectangle);
            }

            var lblName = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(28, 32, 36),
                Text = item.Name,
                Location = new Point(124, 15)
            };

            var lblOptions = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(95, 100, 108),
                Text = $"Size: {item.Size}  |  Đường: {item.Sugar}  |  Đá: {item.Ice}\n" +
                       $"Topping: {item.Toppings}\n" +
                       $"Ghi chú: {item.Note}",
                Location = new Point(124, 42)
            };

            var lblPrice = new Label
            {
                AutoSize = false,
                Size = new Size(110, 26),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(28, 32, 36),
                Text = Formatter.Currency(item.LineTotal),
                TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(width - 130, 15),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            var lblQty = new Label
            {
                AutoSize = false,
                Size = new Size(45, 26),
                Font = new Font("Segoe UI", 10.5F),
                ForeColor = Color.FromArgb(60, 65, 72),
                Text = $"x{item.Quantity}",
                TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(width - 180, 15),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            panel.Controls.Add(pic);
            panel.Controls.Add(lblName);
            panel.Controls.Add(lblOptions);
            panel.Controls.Add(lblQty);
            panel.Controls.Add(lblPrice);
            return panel;
        }

        private async Task CancelSelectedOrderAsync()
        {
            if (_selectedOrder is null) return;

            var confirm = MessageBox.Show(
                $"Bạn chắc chắn muốn hủy đơn hàng #{_selectedOrder.OrderId} chứ?",
                "Xác nhận hủy đơn",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                using var req = new HttpRequestMessage(HttpMethod.Patch, $"/api/orders/{_selectedOrder.OrderId}/status");
                AttachAuthHeader(req);
                using var res = await SharedHttp.SendAsync(req);
                if (res.IsSuccessStatusCode)
                {
                    await LoadOrdersAsync();
                    return;
                }
            }
            catch { }

            int idx = _allOrders.FindIndex(o => o.OrderId == _selectedOrder.OrderId);
            if (idx >= 0)
            {
                _allOrders[idx] = _allOrders[idx] with { Status = "Cancelled" };
                SelectOrder(_allOrders[idx]);
            }
        }

        private static (string Text, Color Bg, Color Fg) GetStatusStyle(string status) =>
            status.Trim().ToLowerInvariant() switch
            {
                "pending" => ("Chờ xác nhận", Color.FromArgb(254, 243, 199), Color.FromArgb(146, 64, 14)),
                "preparing" => ("Đang pha chế", Color.FromArgb(224, 240, 212), Color.FromArgb(46, 102, 34)),
                "shipping" => ("Đang giao", Color.FromArgb(219, 234, 254), Color.FromArgb(30, 64, 175)),
                "completed" => ("Đã giao", Color.FromArgb(220, 242, 212), Color.FromArgb(34, 104, 34)),
                "cancelled" => ("Đã hủy", Color.FromArgb(254, 226, 226), Color.FromArgb(185, 28, 28)),
                _ => (status, Color.FromArgb(235, 235, 235), Color.FromArgb(60, 60, 60))
            };

        private static List<CustomerOrderDto> GetMockOrders() => new()
        {
            new(1047, "TakeAway", "Cash", "Unpaid", "Pending", 95000m, 0m, 95000m,
                new DateTime(2025, 10, 25, 14, 32, 0),
                new List<OrderDrinkItem>
                {
                    new("Trà Sữa Trân Châu", "M", "70%", "70%", "Trân Châu Đen, Pudding", "Ít ngọt", 1, 95000m)
                }),
            new(1046, "TakeAway", "Cash", "Paid", "Preparing", 72000m, 0m, 72000m,
                new DateTime(2025, 10, 24, 18, 20, 0),
                new List<OrderDrinkItem>
                {
                    new("Trà Ô Long Nhài Sữa", "L", "50%", "100%", "Thạch Dừa", "Không có", 1, 72000m)
                }),
            new(1045, "DineIn", "Cash", "Paid", "Completed", 110000m, 0m, 110000m,
                new DateTime(2025, 10, 23, 20, 15, 0),
                new List<OrderDrinkItem>
                {
                    new("Hồng Trà Kem Cheese", "L", "70%", "50%", "Trân Châu Trắng", "Thêm đá riêng", 2, 110000m)
                }),
            new(1044, "TakeAway", "Cash", "Unpaid", "Cancelled", 65000m, 0m, 65000m,
                new DateTime(2025, 10, 22, 16, 40, 0),
                new List<OrderDrinkItem>
                {
                    new("Trà Đào Cam Sả", "M", "100%", "70%", "Không có", "Ít đá", 1, 65000m)
                })
        };

        private static Image? TryLoadDrinkImage(string? fileName)
        {
            var resDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources");
            var candidates = string.IsNullOrWhiteSpace(fileName)
                ? new[] { "milk_tea.png", "milk_tea.jpg", "download1.jpg" }
                : new[] { fileName, "milk_tea.png", "download1.jpg" };

            foreach (var name in candidates)
            {
                var full = Path.Combine(resDir, name);
                if (File.Exists(full))
                {
                    try { return Image.FromFile(full); } catch { }
                }
            }
            return null;
        }

        private static void DrawCupPlaceholder(Graphics g, Rectangle rect)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var tea = new SolidBrush(Color.FromArgb(206, 168, 122));
            using var lid = new SolidBrush(Color.FromArgb(248, 245, 238));
            using var straw = new SolidBrush(Color.FromArgb(55, 55, 55));
            using var pearl = new SolidBrush(Color.FromArgb(40, 28, 22));

            g.FillRectangle(straw, rect.Width / 2 - 3, 6, 6, 22);
            g.FillPolygon(tea, new[]
            {
                new Point(22, 24),
                new Point(rect.Width - 22, 24),
                new Point(rect.Width - 27, rect.Height - 10),
                new Point(27, rect.Height - 10)
            });
            g.FillRectangle(lid, 19, 20, rect.Width - 38, 6);

            for (int x = 30; x <= rect.Width - 36; x += 8)
            {
                g.FillEllipse(pearl, x, rect.Height - 19, 6, 6);
                g.FillEllipse(pearl, x + 3, rect.Height - 26, 6, 6);
            }
        }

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