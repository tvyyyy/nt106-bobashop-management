using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using BobaShop.ClientNetworkLogic;
using BobaShop.ClientNetworkLogic.Helpers;
using BobaShop.CustomerApp.Controls;
using BobaShop.CustomerApp.Services;

namespace BobaShop.CustomerApp.Forms
{
    public partial class CartForm : Form
    {
        private static readonly HttpClient SharedHttp = new()
        {
            BaseAddress = new Uri("http://localhost:5227")
        };

        private string? _appliedVoucherCode;
        private decimal _discountAmount;
        private bool _isSyncingSelectAll;

        public CartForm()
        {
            InitializeComponent();

            Load += (_, _) => RenderCartItems();
            Shown += (_, _) => RenderCartItems();
            chkSelectAll.CheckedChanged += ChkSelectAll_CheckedChanged;
            btnApplyVoucher.Click += async (_, _) => await ApplyVoucherAsync();
            btnClearCart.Click += BtnClearCart_Click;
            btnUpdateCart.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
            btnCheckout.Click += async (_, _) => await CheckoutAsync();
        }

        private void RenderCartItems()
        {
            flpCartItems.SuspendLayout();
            flpCartItems.Controls.Clear();

            int rowWidth = Math.Max(960, flpCartItems.ClientSize.Width - 28);
            var items = CartService.Current.Items;

            if (items.Count == 0)
            {
                var emptyLabel = new Label
                {
                    Text = "Giỏ hàng của bạn đang trống. Hãy chọn thêm trà sữa nhé!",
                    Font = new Font("Segoe UI", 11F, FontStyle.Italic),
                    ForeColor = Color.FromArgb(110, 125, 105),
                    Size = new Size(rowWidth, 180),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                flpCartItems.Controls.Add(emptyLabel);
            }
            else
            {
                foreach (var item in items.ToList())
                {
                    var row = new CartItemRow(item, item.ProductImage)
                    {
                        Width = rowWidth,
                        Height = 126,
                        Margin = new Padding(0, 0, 0, 14)
                    };
                    row.ItemUpdated += (_, _) => RecalculateSummary();
                    row.ItemDeleted += (_, _) =>
                    {
                        CartService.Current.RemoveItem(item);
                        RenderCartItems();
                    };
                    flpCartItems.Controls.Add(row);
                }
            }

            flpCartItems.ResumeLayout(true);
            RecalculateSummary();
        }

        private void ChkSelectAll_CheckedChanged(object? sender, EventArgs e)
        {
            if (_isSyncingSelectAll) return;

            bool checkAll = chkSelectAll.Checked;
            foreach (var row in flpCartItems.Controls.OfType<CartItemRow>())
            {
                row.SetSelectedSilent(checkAll);
            }

            RecalculateSummary();
        }

        private void RecalculateSummary()
        {
            var items = CartService.Current.Items;

            _isSyncingSelectAll = true;
            chkSelectAll.Checked = items.Count > 0 && items.All(i => i.IsSelected);
            _isSyncingSelectAll = false;

            decimal subtotal = CartService.Current.SelectedSubtotal;

            if (subtotal <= 0m)
            {
                _discountAmount = 0m;
            }
            else if (_discountAmount > subtotal)
            {
                _discountAmount = subtotal;
            }

            decimal finalTotal = Math.Max(0m, subtotal - _discountAmount);

            lblSubtotal.Text = Formatter.Currency(subtotal);
            lblDiscount.Text = _discountAmount > 0m ? $"-{Formatter.Currency(_discountAmount)}" : "0đ";
            lblFinalTotal.Text = Formatter.Currency(finalTotal);

            btnCheckout.Enabled = subtotal > 0m;
        }

        private async Task ApplyVoucherAsync()
        {
            string code = txtVoucherCode.Text.Trim().ToUpperInvariant();
            decimal subtotal = CartService.Current.SelectedSubtotal;

            if (string.IsNullOrEmpty(code))
            {
                _appliedVoucherCode = null;
                _discountAmount = 0m;
                lblVoucherStatus.ForeColor = Color.FromArgb(180, 60, 50);
                lblVoucherStatus.Text = "Vui lòng nhập mã ưu đãi.";
                RecalculateSummary();
                return;
            }

            if (subtotal <= 0m)
            {
                lblVoucherStatus.ForeColor = Color.FromArgb(180, 60, 50);
                lblVoucherStatus.Text = "Vui lòng chọn ít nhất 1 món trước khi áp mã.";
                return;
            }

            btnApplyVoucher.Enabled = false;
            try
            {
                using var req = new HttpRequestMessage(HttpMethod.Get, $"/api/vouchers/validate?code={Uri.EscapeDataString(code)}&orderAmount={subtotal}");
                AttachAuthHeader(req);

                using var res = await SharedHttp.SendAsync(req);
                var body = await res.Content.ReadAsStringAsync();

                if (!res.IsSuccessStatusCode)
                {
                    _appliedVoucherCode = null;
                    _discountAmount = 0m;
                    lblVoucherStatus.ForeColor = Color.FromArgb(180, 60, 50);
                    lblVoucherStatus.Text = ExtractErrorMessage(body, $"HTTP {(int)res.StatusCode}: Mã giảm giá không hợp lệ.");
                    RecalculateSummary();
                    return;
                }

                using var doc = JsonDocument.Parse(body);
                var root = doc.RootElement;

                decimal discount = 0m;
                if (TryGetDecimal(root, "discountAmount", out var d1)) discount = d1;
                else if (TryGetDecimal(root, "discount", out var d2)) discount = d2;
                else if (TryGetDecimal(root, "discountValue", out var d3)) discount = d3;

                _appliedVoucherCode = code;
                _discountAmount = Math.Min(subtotal, Math.Max(0m, discount));

                lblVoucherStatus.ForeColor = Color.FromArgb(46, 107, 46);
                lblVoucherStatus.Text = $"Đã áp dụng mã {code} (-{Formatter.Currency(_discountAmount)})";
                RecalculateSummary();
            }
            catch (Exception ex)
            {
                lblVoucherStatus.ForeColor = Color.FromArgb(180, 60, 50);
                lblVoucherStatus.Text = $"Không kiểm tra được mã: {ex.Message}";
            }
            finally
            {
                btnApplyVoucher.Enabled = true;
            }
        }

        private void BtnClearCart_Click(object? sender, EventArgs e)
        {
            if (CartService.Current.Items.Count == 0) return;

            var confirm = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa toàn bộ giỏ hàng không?",
                "Xóa giỏ hàng",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                _appliedVoucherCode = null;
                _discountAmount = 0m;
                txtVoucherCode.Clear();
                lblVoucherStatus.Text = string.Empty;
                CartService.Current.ClearAll();
                RenderCartItems();
            }
        }

        private async Task CheckoutAsync()
        {
            var selectedItems = CartService.Current.Items.Where(i => i.IsSelected).ToList();
            if (selectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất một món để thanh toán.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            btnCheckout.Enabled = false;
            var oldText = btnCheckout.Text;
            btnCheckout.Text = "Đang gửi đơn...";

            try
            {
                var payload = new
                {
                    orderType = "TakeAway",
                    paymentMethod = "Cash",
                    voucherCode = _appliedVoucherCode,
                    note = txtOrderNote.Text.Trim(),
                    items = selectedItems.Select(i => new
                    {
                        productId = i.ProductID,
                        quantity = i.Quantity,
                        size = i.Size,
                        sugarLevel = i.SugarLevel,
                        iceLevel = i.IceLevel,
                        note = i.Note,
                        toppingNames = i.Toppings?.Select(t => t.ToppingName).ToList() ?? new List<string>()
                    }).ToList()
                };

                using var req = new HttpRequestMessage(HttpMethod.Post, "/api/orders")
                {
                    Content = JsonContent.Create(payload)
                };
                AttachAuthHeader(req);

                using var res = await SharedHttp.SendAsync(req);
                var body = await res.Content.ReadAsStringAsync();

                if (!res.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        $"HTTP {(int)res.StatusCode} ({res.ReasonPhrase})\n\n{ExtractErrorMessage(body, body)}",
                        "Lỗi đặt đơn",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                CartService.Current.ClearSelected();
                _appliedVoucherCode = null;
                _discountAmount = 0m;

                MessageBox.Show(
                    "Đặt đơn thành công! Quán đã nhận được đơn hàng của bạn.",
                    "Hoàn tất",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể kết nối máy chủ: {ex.Message}", "Lỗi mạng", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnCheckout.Text = oldText;
                btnCheckout.Enabled = CartService.Current.SelectedSubtotal > 0m;
            }
        }

        private static void AttachAuthHeader(HttpRequestMessage request)
        {
            var current = SessionManager.Current;
            var token = current.GetType().GetProperty("Token")?.GetValue(current) as string
                     ?? current.GetType().GetProperty("AccessToken")?.GetValue(current) as string;

            if (string.IsNullOrWhiteSpace(token))
            {
                var sessionObj = current.GetType().GetProperty("Session")?.GetValue(current)
                              ?? current.GetType().GetProperty("CurrentSession")?.GetValue(current);
                if (sessionObj is not null)
                {
                    token = sessionObj.GetType().GetProperty("Token")?.GetValue(sessionObj) as string
                         ?? sessionObj.GetType().GetProperty("AccessToken")?.GetValue(sessionObj) as string;
                }
            }

            if (!string.IsNullOrWhiteSpace(token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
        }

        private static bool TryGetDecimal(JsonElement element, string propertyName, out decimal value)
        {
            value = 0m;
            if (element.ValueKind != JsonValueKind.Object) return false;

            foreach (var prop in element.EnumerateObject())
            {
                if (string.Equals(prop.Name, propertyName, StringComparison.OrdinalIgnoreCase) &&
                    prop.Value.TryGetDecimal(out value))
                {
                    return true;
                }
            }
            return false;
        }

        private static string ExtractErrorMessage(string jsonBody, string fallback)
        {
            if (string.IsNullOrWhiteSpace(jsonBody)) return fallback;
            try
            {
                using var doc = JsonDocument.Parse(jsonBody);
                var root = doc.RootElement;
                if (root.ValueKind == JsonValueKind.Object)
                {
                    foreach (var key in new[] { "message", "title", "error", "detail" })
                    {
                        foreach (var prop in root.EnumerateObject())
                        {
                            if (string.Equals(prop.Name, key, StringComparison.OrdinalIgnoreCase) &&
                                prop.Value.ValueKind == JsonValueKind.String)
                            {
                                return prop.Value.GetString() ?? fallback;
                            }
                        }
                    }
                }
            }
            catch
            {
            }
            return fallback;
        }
    }
}