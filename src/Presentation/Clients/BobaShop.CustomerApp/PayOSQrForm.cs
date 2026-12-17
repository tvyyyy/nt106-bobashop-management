using QRCoder;
using System.Net.Http.Json;
using System.Text.Json;

namespace BobaShop.CustomerApp.Forms;

public partial class PayOSQrForm : Form
{
    private readonly HttpClient _http;
    private readonly long _orderCode;
    private readonly string _qrUrl;
    private readonly int _amount;
    private readonly string _accountName;
    private readonly string _accountNumber;

    private PictureBox _picQr = null!;
    private Label _lblInfo = null!;
    private Label _lblStatus = null!;
    private Button _btnConfirm = null!;
    private System.Windows.Forms.Timer _pollTimer = null!;

    // Khớp 100% với lệnh gọi 6 tham số trong CheckoutForm.cs
    public PayOSQrForm(
        string apiBaseUrl,
        long orderCode,
        string qrCode,
        int amount,
        string accountName,
        string accountNumber)
    {
        _http = new HttpClient { BaseAddress = new Uri(apiBaseUrl.TrimEnd('/') + "/") };
        _orderCode = orderCode;
        _qrUrl = qrCode;
        _amount = amount;
        _accountName = accountName;
        _accountNumber = accountNumber;

        InitializeComponent();
        BuildUi();
        Load += async (_, _) => await LoadQrImageAsync();
    }

    private void BuildUi()
    {
        Text = $"Thanh toán VietQR - Mã GD #{_orderCode}";
        Size = new Size(440, 620);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        BackColor = Color.White;

        var lblTitle = new Label
        {
            Text = "QUÉT MÃ VIETQR ĐỂ THANH TOÁN",
            Font = new Font("Segoe UI", 13, FontStyle.Bold),
            ForeColor = Color.FromArgb(46, 125, 50),
            Dock = DockStyle.Top,
            Height = 45,
            TextAlign = ContentAlignment.MiddleCenter
        };

        _picQr = new PictureBox
        {
            Size = new Size(320, 320),
            Location = new Point(52, 55),
            SizeMode = PictureBoxSizeMode.Zoom,
            BorderStyle = BorderStyle.FixedSingle
        };

        _lblInfo = new Label
        {
            Location = new Point(20, 385),
            Size = new Size(385, 65),
            Font = new Font("Segoe UI", 10, FontStyle.Regular),
            TextAlign = ContentAlignment.MiddleCenter,
            Text = $"Chủ TK: {_accountName} | STK: {_accountNumber}\nSố tiền: {_amount:N0} đ"
        };

        _lblStatus = new Label
        {
            Location = new Point(20, 455),
            Size = new Size(385, 30),
            Font = new Font("Segoe UI", 9.5f, FontStyle.Italic),
            ForeColor = Color.DarkOrange,
            TextAlign = ContentAlignment.MiddleCenter,
            Text = "Mở app Ngân hàng hoặc MoMo trên điện thoại để quét mã"
        };

        _btnConfirm = new Button
        {
            Text = "Tôi đã chuyển khoản (Xác nhận)",
            Location = new Point(45, 500),
            Size = new Size(215, 42),
            BackColor = Color.FromArgb(46, 125, 50),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        };
        _btnConfirm.Click += async (_, _) => await ConfirmPaidAsync();

        var btnCancel = new Button
        {
            Text = "Hủy",
            Location = new Point(270, 500),
            Size = new Size(110, 42),
            Font = new Font("Segoe UI", 10),
            DialogResult = DialogResult.Cancel
        };

        Controls.AddRange([lblTitle, _picQr, _lblInfo, _lblStatus, _btnConfirm, btnCancel]);

        _pollTimer = new System.Windows.Forms.Timer { Interval = 3000 };
        _pollTimer.Tick += async (_, _) => await CheckStatusAsync();
        FormClosed += (_, _) =>
        {
            _pollTimer.Stop();
            _http.Dispose();
        };
    }

    private Task LoadQrImageAsync()
    {
        try
        {
            using var qrGenerator = new QRCodeGenerator();
            using var qrData = qrGenerator.CreateQrCode(_qrUrl, QRCodeGenerator.ECCLevel.M);
            using var qrCode = new QRCode(qrData);
            _picQr.Image = qrCode.GetGraphic(10);

            _pollTimer.Start();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không tạo được mã QR: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        return Task.CompletedTask;
    }

    private async Task CheckStatusAsync()
    {
        try
        {
            var data = await _http.GetFromJsonAsync<JsonElement>($"api/payments/status/{_orderCode}");
            if (data.TryGetProperty("isPaid", out var paidProp) && paidProp.GetBoolean())
            {
                _pollTimer.Stop();
                DialogResult = DialogResult.OK;
                Close();
            }
        }
        catch { }
    }

    private async Task ConfirmPaidAsync()
    {
        _btnConfirm.Enabled = false;
        try
        {
            var resp = await _http.PostAsync($"api/payments/confirm/{_orderCode}", null);
            if (resp.IsSuccessStatusCode)
            {
                _pollTimer.Stop();
                DialogResult = DialogResult.OK;
                Close();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi xác nhận: {ex.Message}");
            _btnConfirm.Enabled = true;
        }
    }
}