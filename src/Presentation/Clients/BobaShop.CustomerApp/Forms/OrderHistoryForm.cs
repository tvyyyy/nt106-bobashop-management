using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using BobaShop.Application.DTOs.Orders;
using BobaShop.ClientNetworkLogic;
using BobaShop.ClientNetworkLogic.Helpers;
using BobaShop.ClientNetworkLogic.Services;
using BobaShop.ClientNetworkLogic.Theme;
using BobaShop.CustomerApp.Services;
using BobaShop.Domain.Enums;

namespace BobaShop.CustomerApp.Forms
{
    public partial class OrderHistoryForm : Form
    {
        private readonly string _accessToken;
        private readonly OrderApiService _orderApi = new();
        private OrderSignalRClient? _signalRClient;
        private List<OrderSummaryDto> _allOrders = new();
        private OrderDto? _selectedOrder;
        private string? _loadErrorMessage;
        private bool _isLoadingList;

        public OrderHistoryForm(string? accessToken = null)
        {
            _accessToken = accessToken ?? string.Empty;
            InitializeComponent();
            OrderDialogLayout.Configure(this);

            cboStatusFilter.SelectedIndex = 0;
            cboDateFilter.SelectedIndex = 0;

            SetupCardStyling();
            SetupEvents();
            ClearOrderDetail();
        }

        private void SetupCardStyling()
        {
            pnlHeader.Paint += (_, e) =>
            {
                using var pen = new Pen(AppColors.Divider);
                e.Graphics.DrawLine(pen, 0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1);
            };
            ApplyCardBorder(pnlLeftCard, 12);
            ApplyCardBorder(pnlSummaryCard, 12);
            ApplyCardBorder(pnlItemsCard, 12);

            flpOrders.Padding = new Padding(0, 2, 0, 12);
            ApplyRoundRegion(lblStatusBadge, 14);
            ApplyRoundRegion(btnRefresh, 10);
            ApplyRoundRegion(btnReorder, 10);
            ApplyRoundRegion(btnCancelOrder, 10);

            lblItemsHeader.Paint += (_, e) =>
            {
                using var pen = new Pen(AppColors.Divider);
                e.Graphics.DrawLine(pen, 0, lblItemsHeader.Height - 1, lblItemsHeader.Width, lblItemsHeader.Height - 1);
            };
            pnlSearchWrap.Paint += (_, e) =>
            {
                using var pen = new Pen(AppColors.Divider);
                e.Graphics.DrawLine(pen, 0, pnlSearchWrap.Height - 1, pnlSearchWrap.Width, pnlSearchWrap.Height - 1);
            };
        }

        private void SetupEvents()
        {
            btnBack.Click += (_, _) => Close();
            btnRefresh.Click += async (_, _) => await LoadOrdersAsync();
            btnReorder.Click += (_, _) => ReorderSelectedOrder();
            btnCancelOrder.Click += async (_, _) => await CancelSelectedOrderAsync();

            txtSearchOrder.TextChanged += (_, _) => _ = ApplyFiltersAndSelectAsync();
            cboStatusFilter.SelectedIndexChanged += (_, _) => _ = ApplyFiltersAndSelectAsync();
            cboDateFilter.SelectedIndexChanged += (_, _) => _ = ApplyFiltersAndSelectAsync();

            flpOrders.Resize += (_, _) =>
            {
                int w = Math.Max(220, flpOrders.ClientSize.Width - 20);
                foreach (Control c in flpOrders.Controls)
                {
                    c.Width = w;
                }
            };
            flpOrderItems.Resize += (_, _) =>
            {
                int w = Math.Max(300, flpOrderItems.ClientSize.Width - 4);
                foreach (Control c in flpOrderItems.Controls)
                {
                    c.Width = w;
                }
            };

            Shown += async (_, _) =>
            {
                var spacer = new Panel { Dock = DockStyle.Top, Height = 12, BackColor = Color.FromArgb(245, 246, 248) };
                pnlRightColumn.Controls.Add(spacer);
                pnlRightColumn.Controls.SetChildIndex(spacer, 1);

                ApplyRoundRegion(lblStatusBadge, 14);
                ApplyRoundRegion(btnRefresh, 10);
                ApplyRoundRegion(btnReorder, 10);
                ApplyRoundRegion(btnCancelOrder, 10);

                await LoadOrdersAsync();
                await InitSignalRAsync();
            };

            FormClosing += async (_, _) =>
            {
                if (_signalRClient is not null)
                {
                    await _signalRClient.DisposeAsync();
                    _signalRClient = null;
                }
                _orderApi.Dispose();
            };
        }

        private async Task InitSignalRAsync()
        {
            try
            {
                _signalRClient = new OrderSignalRClient(accessToken: ResolveToken());
                _signalRClient.OrderCreated += order =>
                {
                    if (IsDisposed) return;
                    void HandleCreated()
                    {
                        if (_allOrders.All(o => o.OrderID != order.OrderID))
                        {
                            _ = LoadOrdersAsync();
                        }
                    }

                    if (InvokeRequired) Invoke(new Action(HandleCreated));
                    else HandleCreated();
                };
                _signalRClient.OrderStatusChanged += change =>
                {
                    if (IsDisposed) return;
                    if (InvokeRequired) Invoke(new Action(() => HandleStatusChanged(change)));
                    else HandleStatusChanged(change);
                };
                await _signalRClient.StartAsync();
            }
            catch
            {
                // SignalR is best-effort; manual refresh remains available.
            }
        }

        private void HandleStatusChanged(OrderStatusChangedDto change)
        {
            int idx = _allOrders.FindIndex(o => o.OrderID == change.OrderID);
            if (idx >= 0)
            {
                _allOrders[idx] = _allOrders[idx] with { Status = change.NewStatus };
                RenderOrderList();
            }

            if (_selectedOrder?.OrderID == change.OrderID)
            {
                _ = SelectOrderAsync(change.OrderID);
            }
            else if (idx < 0)
            {
                _ = LoadOrdersAsync();
            }
        }

        private async Task LoadOrdersAsync()
        {
            if (_isLoadingList) return;
            _isLoadingList = true;
            btnRefresh.Enabled = false;
            _loadErrorMessage = null;

            try
            {
                var result = await _orderApi.GetMyOrdersAsync(accessToken: ResolveToken());
                if (result.Success && result.Data is not null)
                {
                    _allOrders = result.Data
                        .OrderByDescending(o => o.CreatedAt)
                        .ThenByDescending(o => o.OrderID)
                        .ToList();
                    await ApplyFiltersAndSelectAsync();
                }
                else
                {
                    _allOrders = new List<OrderSummaryDto>();
                    _loadErrorMessage = string.IsNullOrWhiteSpace(result.Message)
                        ? "Không thể tải danh sách đơn hàng."
                        : result.Message;
                    RenderOrderList();
                    ClearOrderDetail();
                }
            }
            finally
            {
                _isLoadingList = false;
                btnRefresh.Enabled = true;
            }
        }

        private List<OrderSummaryDto> GetFilteredOrders()
        {
            IEnumerable<OrderSummaryDto> query = _allOrders;

            string kw = txtSearchOrder.Text.Trim().TrimStart('#');
            if (!string.IsNullOrEmpty(kw))
            {
                query = query.Where(o => o.OrderID.ToString().Contains(kw, StringComparison.OrdinalIgnoreCase));
            }

            var statusFilter = GetSelectedStatusFilter();
            if (statusFilter.HasValue)
            {
                query = query.Where(o => o.Status == statusFilter.Value);
            }

            var fromLocal = GetSelectedDateCutoff();
            if (fromLocal.HasValue)
            {
                query = query.Where(o =>
                {
                    var local = o.CreatedAt.Kind == DateTimeKind.Utc ? o.CreatedAt.ToLocalTime() : o.CreatedAt;
                    return local >= fromLocal.Value;
                });
            }

            return query.ToList();
        }

        private OrderStatus? GetSelectedStatusFilter() => cboStatusFilter.SelectedIndex switch
        {
            1 => OrderStatus.Pending,
            2 => OrderStatus.Preparing,
            3 => OrderStatus.Completed,
            4 => OrderStatus.Cancelled,
            _ => null
        };

        private DateTime? GetSelectedDateCutoff()
        {
            var today = DateTime.Today;
            return cboDateFilter.SelectedIndex switch
            {
                1 => today,
                2 => today.AddDays(-6),
                3 => today.AddDays(-29),
                _ => null
            };
        }

        private async Task ApplyFiltersAndSelectAsync()
        {
            var filtered = RenderOrderList();
            if (filtered.Count == 0)
            {
                ClearOrderDetail();
                return;
            }

            int targetId = _selectedOrder is not null && filtered.Any(o => o.OrderID == _selectedOrder.OrderID)
                ? _selectedOrder.OrderID
                : filtered[0].OrderID;

            await SelectOrderAsync(targetId);
        }

        private void ClearOrderDetail()
        {
            _selectedOrder = null;
            lblOrderIdValue.Text = "--";
            lblOrderDateValue.Text = "--";
            lblOrderTypeValue.Text = "--";
            lblPaymentValue.Text = "--";
            lblTotalValue.Text = "0 ₫";
            lblPriceBreakdown.Text = string.Empty;
            lblItemsHeader.Text = "Chi tiết món đã đặt";

            lblStatusBadge.Text = "Chưa có đơn";
            lblStatusBadge.BackColor = Color.FromArgb(235, 235, 235);
            lblStatusBadge.ForeColor = Color.FromArgb(90, 95, 102);

            flpOrderItems.Controls.Clear();
            btnReorder.Enabled = false;
            btnReorder.BackColor = Color.FromArgb(200, 203, 210);
            btnCancelOrder.Enabled = false;
            btnCancelOrder.BackColor = Color.FromArgb(200, 203, 210);
        }

        private List<OrderSummaryDto> RenderOrderList()
        {
            flpOrders.SuspendLayout();
            flpOrders.Controls.Clear();

            if (!string.IsNullOrWhiteSpace(_loadErrorMessage))
            {
                lblOrderCount.Text = "Lỗi tải dữ liệu";
                flpOrders.Controls.Add(new Label
                {
                    AutoSize = false,
                    Size = new Size(Math.Max(220, flpOrders.ClientSize.Width - 24), 110),
                    Font = CustomerFonts.Create(9.5F),
                    ForeColor = AppColors.Error,
                    Text = _loadErrorMessage,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Margin = new Padding(12, 20, 12, 0)
                });
                flpOrders.ResumeLayout(true);
                return new List<OrderSummaryDto>();
            }

            var filtered = GetFilteredOrders();
            lblOrderCount.Text = filtered.Count == _allOrders.Count
                ? $"{filtered.Count} đơn hàng"
                : $"{filtered.Count}/{_allOrders.Count} đơn hàng";

            if (filtered.Count == 0)
            {
                string emptyText = _allOrders.Count == 0
                    ? "Tài khoản này chưa có đơn hàng nào."
                    : "Không tìm thấy đơn hàng phù hợp bộ lọc.";

                flpOrders.Controls.Add(new Label
                {
                    AutoSize = false,
                    Size = new Size(Math.Max(220, flpOrders.ClientSize.Width - 24), 96),
                    Font = CustomerFonts.Create(9.5F, FontStyle.Italic),
                    ForeColor = AppColors.TextSecondary,
                    Text = emptyText,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Margin = new Padding(12, 20, 12, 0)
                });
                flpOrders.ResumeLayout(true);
                return filtered;
            }

            int width = flpOrders.ClientSize.Width;
            foreach (var order in filtered)
            {
                flpOrders.Controls.Add(CreateOrderListRow(order, width));
            }
            flpOrders.ResumeLayout(true);
            return filtered;
        }

        private Panel CreateOrderListRow(OrderSummaryDto order, int width)
        {
            bool isSelected = _selectedOrder?.OrderID == order.OrderID;
            var row = new Panel
            {
                Size = new Size(Math.Max(220, width - 20), 74),
                BackColor = isSelected ? Color.FromArgb(232, 245, 224) : Color.White,
                Margin = new Padding(10, 10, 10, 0),
                Cursor = Cursors.Hand
            };
            ApplyRoundRegion(row, 8);
            row.Paint += (_, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var path = CreateRoundRect(new Rectangle(0, 0, row.Width - 1, row.Height - 1), 8);
                using var pen = new Pen(isSelected ? Color.FromArgb(168, 208, 148) : Color.FromArgb(230, 233, 238), 1.2f);
                e.Graphics.DrawPath(pen, path);
            };

            var localTime = order.CreatedAt.Kind == DateTimeKind.Utc ? order.CreatedAt.ToLocalTime() : order.CreatedAt;
            var lblId = new Label
            {
                AutoSize = true,
                Font = CustomerFonts.Create(10.5F, FontStyle.Bold),
                ForeColor = AppColors.TextPrimary,
                Text = $"#{order.OrderID}",
                Location = new Point(12, 12)
            };
            var lblDate = new Label
            {
                AutoSize = true,
                Font = CustomerFonts.Create(8.8F),
                ForeColor = AppColors.TextSecondary,
                Text = $"{localTime:dd/MM/yyyy HH:mm}",
                Location = new Point(12, 42)
            };

            var (stText, stBg, stFg) = GetStatusStyle(order.Status);
            var lblBadge = new Label
            {
                AutoSize = false,
                Size = new Size(122, 24),
                BackColor = stBg,
                ForeColor = stFg,
                Font = CustomerFonts.Create(8.2F, FontStyle.Bold),
                Text = stText,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(row.Width - 134, 11),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            ApplyRoundRegion(lblBadge, 12);

            var lblPrice = new Label
            {
                AutoSize = false,
                Size = new Size(122, 22),
                Font = CustomerFonts.Create(9.8F, FontStyle.Bold),
                ForeColor = AppColors.TextPrimary,
                Text = Formatter.Currency(order.FinalAmount),
                TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(row.Width - 134, 41),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            void Pick(object? _, EventArgs __) => _ = SelectOrderAsync(order.OrderID);
            row.Click += Pick;
            foreach (Control c in new Control[] { lblId, lblDate, lblBadge, lblPrice })
            {
                c.Click += Pick;
                row.Controls.Add(c);
            }
            return row;
        }

        private async Task SelectOrderAsync(int orderId)
        {
            var res = await _orderApi.GetMyOrderByIdAsync(orderId, ResolveToken());
            if (!res.Success || res.Data is null)
            {
                if (!string.IsNullOrWhiteSpace(res.Message))
                {
                    MessageBox.Show(res.Message, "Không tải được chi tiết đơn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                return;
            }

            var order = res.Data;
            _selectedOrder = order;
            RenderOrderList();

            var localTime = order.CreatedAt.Kind == DateTimeKind.Utc ? order.CreatedAt.ToLocalTime() : order.CreatedAt;
            var (stText, stBg, stFg) = GetStatusStyle(order.Status);

            lblOrderIdValue.Text = $"#{order.OrderID}";
            lblOrderDateValue.Text = $"{localTime:dd/MM/yyyy HH:mm}";
            lblOrderTypeValue.Text = order.OrderType == OrderType.DineIn
                ? (order.TableID.HasValue ? $"Tại quán (Bàn #{order.TableID})" : "Tại quán")
                : "Mang về";
            lblPaymentValue.Text = $"{FormatPaymentMethod(order.PaymentMethod)} • {FormatPaymentStatus(order.PaymentStatus)}";
            lblTotalValue.Text = Formatter.Currency(order.FinalAmount);
            lblPriceBreakdown.Text = order.DiscountAmount > 0
                ? $"Tạm tính: {Formatter.Currency(order.TotalAmount)}  |  Giảm giá: -{Formatter.Currency(order.DiscountAmount)}"
                : string.Empty;

            lblStatusBadge.Text = stText;
            lblStatusBadge.BackColor = stBg;
            lblStatusBadge.ForeColor = stFg;
            ApplyRoundRegion(lblStatusBadge, 14);

            int totalCups = order.Items.Sum(i => i.Quantity);
            lblItemsHeader.Text = $"Chi tiết món đã đặt ({totalCups} món)";

            flpOrderItems.SuspendLayout();
            flpOrderItems.Controls.Clear();
            int itemWidth = Math.Max(300, flpOrderItems.ClientSize.Width - 4);
            foreach (var item in order.Items)
            {
                flpOrderItems.Controls.Add(CreateDrinkDetailRow(item, itemWidth));
            }
            flpOrderItems.ResumeLayout(true);

            bool canReorder = order.Items.Count > 0;
            btnReorder.Enabled = canReorder;
            btnReorder.BackColor = canReorder ? AppColors.Primary : Color.FromArgb(200, 203, 210);

            bool canCancel = order.Status == OrderStatus.Pending;
            btnCancelOrder.Enabled = canCancel;
            btnCancelOrder.BackColor = canCancel ? Color.FromArgb(235, 87, 78) : Color.FromArgb(200, 203, 210);
        }

        private Panel CreateDrinkDetailRow(OrderDetailDto item, int width)
        {
            var panel = new Panel { Size = new Size(width, 114), BackColor = Color.White, Margin = Padding.Empty };
            panel.Paint += (_, e) =>
            {
                using var pen = new Pen(AppColors.Divider);
                e.Graphics.DrawLine(pen, 0, panel.Height - 1, panel.Width, panel.Height - 1);
            };

            var pic = new PictureBox
            {
                Size = new Size(78, 82),
                Location = new Point(18, 16),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(245, 240, 232)
            };
            ApplyRoundRegion(pic, 10);
            var img = ProductImages.Find(item.ProductName);
            if (img is not null) pic.Image = img;
            else pic.Paint += (_, e) => DrawCupPlaceholder(e.Graphics, pic.ClientRectangle);

            string toppingsText = item.Toppings.Count > 0
                ? string.Join(", ", item.Toppings.Select(t => t.ToppingName))
                : "Không có";
            string noteText = string.IsNullOrWhiteSpace(item.Note) ? "Không có" : item.Note;

            var lblName = new Label
            {
                AutoSize = true,
                Font = CustomerFonts.Create(10.5F, FontStyle.Bold),
                ForeColor = AppColors.TextPrimary,
                Text = item.ProductName,
                Location = new Point(112, 14)
            };
            var lblOptions = new Label
            {
                AutoSize = false,
                Size = new Size(Math.Max(200, width - 295), 62),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Font = CustomerFonts.Create(9F),
                ForeColor = AppColors.TextSecondary,
                Text = $"Size: {item.Size}  |  Đường: {FormatSugar(item.SugarLevel)}  |  Đá: {FormatIce(item.IceLevel)}\nTopping: {toppingsText}\nGhi chú: {noteText}",
                Location = new Point(112, 40)
            };

            decimal lineTotal = (item.UnitPrice + item.Toppings.Sum(t => t.Price)) * item.Quantity;
            var lblPrice = new Label
            {
                AutoSize = false,
                Size = new Size(108, 26),
                Font = CustomerFonts.Create(10.5F, FontStyle.Bold),
                ForeColor = AppColors.TextPrimary,
                Text = Formatter.Currency(lineTotal),
                TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(width - 124, 14),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            var lblQty = new Label
            {
                AutoSize = false,
                Size = new Size(44, 26),
                Font = CustomerFonts.Create(10F),
                ForeColor = AppColors.TextSecondary,
                Text = $"x{item.Quantity}",
                TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(width - 172, 14),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            panel.Controls.AddRange(new Control[] { pic, lblName, lblOptions, lblQty, lblPrice });
            return panel;
        }

        private void ReorderSelectedOrder()
        {
            if (_selectedOrder is null || _selectedOrder.Items.Count == 0) return;

            foreach (var item in _selectedOrder.Items)
            {
                var cartItem = new CartItem
                {
                    ProductID = item.ProductID,
                    ProductName = item.ProductName,
                    ProductImage = ProductImages.Find(item.ProductName),
                    BasePrice = item.UnitPrice,
                    Quantity = item.Quantity,
                    Size = item.Size.ToString(),
                    SugarLevel = FormatSugar(item.SugarLevel),
                    IceLevel = FormatIce(item.IceLevel),
                    Note = item.Note ?? string.Empty,
                    Toppings = item.Toppings
                        .Select(t => new CartTopping
                        {
                            ToppingID = t.ToppingID,
                            ToppingName = t.ToppingName,
                            Price = t.Price
                        })
                        .ToList(),
                    IsSelected = true
                };

                CartService.Current.AddItem(cartItem);
            }

            MessageBox.Show(
                $"Đã thêm {_selectedOrder.Items.Count} món từ đơn #{_selectedOrder.OrderID} vào giỏ hàng.",
                "Đặt lại thành công",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private async Task CancelSelectedOrderAsync()
        {
            if (_selectedOrder is null) return;
            if (MessageBox.Show(
                $"Bạn chắc chắn muốn hủy đơn hàng #{_selectedOrder.OrderID} chứ?",
                "Xác nhận hủy đơn",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            btnCancelOrder.Enabled = false;
            try
            {
                var result = await _orderApi.CancelMyOrderAsync(_selectedOrder.OrderID, "Khách hàng yêu cầu hủy đơn", ResolveToken());
                if (!result.Success)
                {
                    MessageBox.Show(result.Message, "Không thể hủy đơn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                await LoadOrdersAsync();
            }
            finally
            {
                btnCancelOrder.Enabled = _selectedOrder?.Status == OrderStatus.Pending;
            }
        }

        private static string FormatSugar(SugarLevel level) => level switch
        {
            SugarLevel.Percent0 => "0%",
            SugarLevel.Percent30 => "30%",
            SugarLevel.Percent50 => "50%",
            SugarLevel.Percent70 => "70%",
            SugarLevel.Percent100 => "100%",
            _ => level.ToString()
        };

        private static string FormatIce(IceLevel level) => level switch
        {
            IceLevel.NoIce => "Không đá",
            IceLevel.Less => "Ít đá",
            IceLevel.Normal => "Bình thường",
            IceLevel.Extra => "Nhiều đá",
            _ => level.ToString()
        };

        private static string FormatPaymentMethod(PaymentMethod method) => method switch
        {
            PaymentMethod.Cash => "Tiền mặt",
            PaymentMethod.PayOS => "PayOS",
            _ => method.ToString()
        };

        private static string FormatPaymentStatus(PaymentStatus status) => status switch
        {
            PaymentStatus.Unpaid => "Chưa thanh toán",
            PaymentStatus.Paid => "Đã thanh toán",
            PaymentStatus.Failed => "Thanh toán thất bại",
            PaymentStatus.Refunded => "Đã hoàn tiền",
            _ => status.ToString()
        };

        private static (string Text, Color Bg, Color Fg) GetStatusStyle(OrderStatus status) => status switch
        {
            OrderStatus.Pending => ("Chờ xác nhận", Color.FromArgb(254, 243, 199), Color.FromArgb(146, 64, 14)),
            OrderStatus.Preparing => ("Đang pha chế", Color.FromArgb(224, 240, 212), Color.FromArgb(46, 102, 34)),
            OrderStatus.Completed => ("Đã hoàn thành", Color.FromArgb(220, 242, 212), Color.FromArgb(34, 104, 34)),
            OrderStatus.Cancelled => ("Đã hủy", Color.FromArgb(254, 226, 226), Color.FromArgb(185, 28, 28)),
            _ => (status.ToString(), Color.FromArgb(235, 235, 235), Color.FromArgb(60, 60, 60))
        };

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
                new Point(20, 22),
                new Point(rect.Width - 20, 22),
                new Point(rect.Width - 25, rect.Height - 10),
                new Point(25, rect.Height - 10)
            });
            g.FillRectangle(lid, 17, 18, rect.Width - 34, 6);

            for (int x = 28; x <= rect.Width - 34; x += 8)
            {
                g.FillEllipse(pearl, x, rect.Height - 18, 5, 5);
                g.FillEllipse(pearl, x + 3, rect.Height - 25, 5, 5);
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
                using var pen = new Pen(AppColors.Border, 1.2f);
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

        private string? ResolveToken() => !string.IsNullOrWhiteSpace(_accessToken) ? _accessToken : SessionManager.Current.AccessToken;
    }
}
