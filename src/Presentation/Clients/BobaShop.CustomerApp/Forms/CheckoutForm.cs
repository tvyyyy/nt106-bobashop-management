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
using BobaShop.ClientNetworkLogic.Theme;

namespace BobaShop.CustomerApp.Forms;

public partial class CheckoutForm : Form
{
    private static readonly HttpClient SharedHttp = new()
    {
        BaseAddress = new Uri("http://localhost:5227")
    };

    private readonly IReadOnlyList<CartItem> _items;
    private readonly string? _voucherCode;
    private readonly decimal _discountAmount;
    private readonly string _initialNote;

    private readonly RadioButton _rbTakeaway;
    private readonly RadioButton _rbDineIn;
    private readonly ComboBox _cboTable;
    private readonly Label _lblTableCaption;
    private readonly TextBox _txtNote;
    private readonly Button _btnConfirm;
    private readonly Button _btnCancel;

    public CheckoutForm(
        IReadOnlyList<CartItem> items,
        string? voucherCode,
        decimal discountAmount,
        string initialNote)
    {
        _items = items;
        _voucherCode = voucherCode;
        _discountAmount = discountAmount;
        _initialNote = initialNote;

        Text = "Xác nhận thanh toán - BobaShop";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = AppColors.Background;
        ClientSize = new Size(480, 560);

        var lblTitle = new Label
        {
            Text = "XÁC NHẬN ĐƠN HÀNG",
            Font = AppFonts.Heading,
            ForeColor = AppColors.Primary,
            Location = new Point(24, 20),
            AutoSize = true
        };

        var lblOrderType = new Label
        {
            Text = "Hình thức nhận món:",
            Font = AppFonts.BodyBold,
            ForeColor = AppColors.TextPrimary,
            Location = new Point(24, 64),
            AutoSize = true
        };

        _rbTakeaway = new RadioButton
        {
            Text = "Mang về (Takeaway)",
            Font = AppFonts.Body,
            ForeColor = AppColors.TextPrimary,
            Location = new Point(28, 92),
            AutoSize = true,
            Checked = true
        };

        _rbDineIn = new RadioButton
        {
            Text = "Dùng tại quán (Dine-in)",
            Font = AppFonts.Body,
            ForeColor = AppColors.TextPrimary,
            Location = new Point(230, 92),
            AutoSize = true
        };

        _lblTableCaption = new Label
        {
            Text = "Chọn bàn phục vụ:",
            Font = AppFonts.BodyBold,
            ForeColor = AppColors.TextPrimary,
            Location = new Point(24, 128),
            AutoSize = true,
            Enabled = false
        };

        _cboTable = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = AppFonts.Body,
            Location = new Point(24, 154),
            Size = new Size(432, 32),
            Enabled = false
        };
        for (int i = 1; i <= 15; i++)
        {
            _cboTable.Items.Add(new TableOption(i, $"Bàn số {i:D2}"));
        }
        _cboTable.SelectedIndex = 0;

        _rbDineIn.CheckedChanged += (_, _) =>
        {
            bool isDineIn = _rbDineIn.Checked;
            _lblTableCaption.Enabled = isDineIn;
            _cboTable.Enabled = isDineIn;
        };

        var lblPayment = new Label
        {
            Text = "Phương thức thanh toán:",
            Font = AppFonts.BodyBold,
            ForeColor = AppColors.TextPrimary,
            Location = new Point(24, 198),
            AutoSize = true
        };

        var lblPaymentValue = new Label
        {
            Text = "Tiền mặt (Cash - Thanh toán khi nhận món)",
            Font = AppFonts.Body,
            ForeColor = AppColors.Primary,
            Location = new Point(28, 224),
            AutoSize = true
        };

        var lblNote = new Label
        {
            Text = "Ghi chú đơn hàng:",
            Font = AppFonts.BodyBold,
            ForeColor = AppColors.TextPrimary,
            Location = new Point(24, 260),
            AutoSize = true
        };

        _txtNote = new TextBox
        {
            Font = AppFonts.Body,
            Location = new Point(24, 286),
            Size = new Size(432, 56),
            Multiline = true,
            Text = _initialNote
        };

        // Khung tóm tắt tiền
        decimal subtotal = _items.Sum(i => i.TotalPrice);
        decimal finalTotal = Math.Max(0m, subtotal - _discountAmount);

        var summaryPanel = new Panel
        {
            BackColor = AppColors.Surface,
            Location = new Point(24, 358),
            Size = new Size(432, 118),
            BorderStyle = BorderStyle.FixedSingle
        };

        var lblCount = new Label
        {
            Text = $"Số lượng món: {_items.Sum(i => i.Quantity)} ly ({_items.Count} loại)",
            Font = AppFonts.Body,
            ForeColor = AppColors.TextSecondary,
            Location = new Point(14, 12),
            AutoSize = true
        };

        var lblSub = new Label
        {
            Text = $"Tạm tính: {Formatter.Currency(subtotal)}",
            Font = AppFonts.Body,
            ForeColor = AppColors.TextPrimary,
            Location = new Point(14, 38),
            AutoSize = true
        };

        var lblDisc = new Label
        {
            Text = _discountAmount > 0m
                ? $"Giảm giá ({_voucherCode}): -{Formatter.Currency(_discountAmount)}"
                : "Giảm giá: 0đ",
            Font = AppFonts.Body,
            ForeColor = AppColors.TextSecondary,
            Location = new Point(14, 62),
            AutoSize = true
        };

        var lblTotal = new Label
        {
            Text = $"Thành tiền: {Formatter.Currency(finalTotal)}",
            Font = AppFonts.Heading,
            ForeColor = AppColors.Primary,
            Location = new Point(14, 86),
            AutoSize = true
        };

        summaryPanel.Controls.AddRange([lblCount, lblSub, lblDisc, lblTotal]);

        _btnCancel = new Button
        {
            Text = "Quay lại",
            Font = AppFonts.BodyBold,
            Size = new Size(130, 42),
            Location = new Point(182, 494),
            FlatStyle = FlatStyle.Flat,
            BackColor = AppColors.Surface,
            ForeColor = AppColors.TextPrimary,
            Cursor = Cursors.Hand
        };
        _btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

        _btnConfirm = new Button
        {
            Text = "Xác nhận đặt đơn",
            Font = AppFonts.BodyBold,
            Size = new Size(134, 42),
            Location = new Point(322, 494),
            FlatStyle = FlatStyle.Flat,
            BackColor = AppColors.Primary,
            ForeColor = Color.White,
            Cursor = Cursors.Hand
        };
        _btnConfirm.FlatAppearance.BorderSize = 0;
        _btnConfirm.Click += async (_, _) => await SubmitOrderAsync();

        Controls.AddRange([
            lblTitle, lblOrderType, _rbTakeaway, _rbDineIn,
            _lblTableCaption, _cboTable, lblPayment, lblPaymentValue,
            lblNote, _txtNote, summaryPanel, _btnCancel, _btnConfirm
        ]);
    }

    private async Task SubmitOrderAsync()
    {
        if (!SessionManager.Current.IsAuthenticated)
        {
            MessageBox.Show("Bạn cần đăng nhập trước khi đặt đơn hàng.", "Yêu cầu đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _btnConfirm.Enabled = false;
        _btnCancel.Enabled = false;
        _btnConfirm.Text = "Đang xử lý...";

        try
        {
            bool isDineIn = _rbDineIn.Checked;
            int? tableId = isDineIn && _cboTable.SelectedItem is TableOption opt ? opt.Id : null;

            var payload = new
            {
                orderType = isDineIn ? "DineIn" : "Takeaway",
                paymentMethod = "Cash",
                voucherCode = _voucherCode,
                note = _txtNote.Text.Trim(),
                tableId,
                items = _items.Select(i => new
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
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.Current.AccessToken);

            using var res = await SharedHttp.SendAsync(req);
            var body = await res.Content.ReadAsStringAsync();

            if (!res.IsSuccessStatusCode)
            {
                MessageBox.Show(
                    $"Không thể tạo đơn hàng (HTTP {(int)res.StatusCode}):\n{ExtractErrorMessage(body, body)}",
                    "Lỗi đặt đơn",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(
                "Đặt đơn thành công! Quán đã nhận được đơn hàng của bạn.",
                "Hoàn tất thanh toán",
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
            _btnConfirm.Text = "Xác nhận đặt đơn";
            _btnConfirm.Enabled = true;
            _btnCancel.Enabled = true;
        }
    }

    private static string ExtractErrorMessage(string jsonBody, string fallback)
    {
        if (string.IsNullOrWhiteSpace(jsonBody)) return fallback;
        try
        {
            using var doc = JsonDocument.Parse(jsonBody);
            if (doc.RootElement.ValueKind == JsonValueKind.Object)
            {
                foreach (var key in new[] { "message", "title", "error", "detail" })
                {
                    foreach (var prop in doc.RootElement.EnumerateObject())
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

    private sealed record TableOption(int Id, string Name)
    {
        public override string ToString() => Name;
    }
}