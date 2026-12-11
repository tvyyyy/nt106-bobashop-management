using System.ComponentModel;
using System.Drawing.Drawing2D;
using BobaShop.AdminApp.Services;
using BobaShop.ClientNetworkLogic.Controls;
using BobaShop.ClientNetworkLogic.Helpers;
using BobaShop.ClientNetworkLogic.Theme;

namespace BobaShop.AdminApp.Forms.Auth;

[DesignerCategory("Code")]
public class AdminLoginForm : Form
{
    private const int WindowWidth = 900;
    private const int WindowHeight = 560;
    private const int LeftPanelWidth = 380;
    private const int FormContentWidth = 340;

    private readonly IAdminAuthService _authService;

    private readonly Panel _pnlBrand;
    private readonly Panel _pnlRight;
    private readonly Panel _pnlCard;
    private readonly TextField _txtEmail;
    private readonly TextField _txtPassword;
    private readonly Label _lblEmailError;
    private readonly Label _lblPasswordError;
    private readonly Label _lblError;
    private readonly CheckBox _chkShowPassword;
    private readonly PrimaryButton _btnLogin;

    public AdminLoginForm(IAdminAuthService authService)
    {
        _authService = authService;

        SuspendLayout();

        Text = "BobaShop Quản trị - Đăng nhập";
        AutoScaleMode = AutoScaleMode.None;
        ClientSize = new Size(UiScale.Px(WindowWidth), UiScale.Px(WindowHeight));
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = AppColors.Background;
        ForeColor = AppColors.TextPrimary;
        Font = AppFonts.Body;

        // 1. Cột trái: Banner thương hiệu (vẽ đồ họa GDI+ trực tiếp)
        _pnlBrand = new Panel
        {
            Dock = DockStyle.Left,
            Width = UiScale.Px(LeftPanelWidth),
            BackColor = AppColors.Primary,
        };
        _pnlBrand.Paint += PnlBrand_Paint;

        // 2. Cột phải: Vùng chứa form đăng nhập
        _pnlRight = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = AppColors.Background,
        };

        _pnlCard = new Panel
        {
            Size = new Size(UiScale.Px(FormContentWidth + 64), UiScale.Px(430)),
            BackColor = AppColors.Surface,
        };
        _pnlCard.Paint += PnlCard_Paint;

        int padX = UiScale.Px(32);
        int fieldW = UiScale.Px(FormContentWidth);
        int y = UiScale.Px(32);

        var lblBadge = new Label
        {
            AutoSize = true,
            Font = new Font(AppFonts.Caption.FontFamily, AppFonts.Caption.Size, FontStyle.Bold),
            ForeColor = AppColors.Primary,
            BackColor = Color.FromArgb(232, 245, 233),
            Padding = new Padding(UiScale.Px(8), UiScale.Px(4), UiScale.Px(8), UiScale.Px(4)),
            Text = "HỆ THỐNG QUẢN TRỊ",
            Location = new Point(padX, y),
            UseMnemonic = false,
        };
        _pnlCard.Controls.Add(lblBadge);
        y += lblBadge.PreferredHeight + UiScale.Px(14);

        var lblTitle = new Label
        {
            AutoSize = true,
            Font = AppFonts.Title,
            ForeColor = AppColors.TextPrimary,
            Text = "Đăng nhập quản lý",
            Location = new Point(padX - UiScale.Px(2), y),
            UseMnemonic = false,
        };
        _pnlCard.Controls.Add(lblTitle);
        y += lblTitle.PreferredHeight + UiScale.Px(4);

        var lblSub = new Label
        {
            AutoSize = true,
            Font = AppFonts.Body,
            ForeColor = AppColors.TextSecondary,
            Text = "Vui lòng sử dụng tài khoản quản trị viên được cấp quyền",
            Location = new Point(padX, y),
            UseMnemonic = false,
        };
        _pnlCard.Controls.Add(lblSub);
        y += lblSub.PreferredHeight + UiScale.Px(24);

        // Trường Email
        _txtEmail = CreateField(_pnlCard, "Email quản trị", "admin@bobashop.vn", false, padX, fieldW, ref y, out _lblEmailError);
        _txtEmail.MaxLength = Validator.EmailMaxLength;

        // Trường Mật khẩu
        _txtPassword = CreateField(_pnlCard, "Mật khẩu", "Nhập mật khẩu của bạn", true, padX, fieldW, ref y, out _lblPasswordError);

        // Checkbox hiện mật khẩu
        _chkShowPassword = new CheckBox
        {
            AutoSize = true,
            Text = "Hiển thị mật khẩu",
            ForeColor = AppColors.TextSecondary,
            Location = new Point(padX, y),
            Cursor = Cursors.Hand,
            UseMnemonic = false,
        };
        _pnlCard.Controls.Add(_chkShowPassword);
        y += _chkShowPassword.PreferredSize.Height + UiScale.Px(10);

        // Nhãn báo lỗi tổng (sai mật khẩu / không có quyền Admin)
        _lblError = new Label
        {
            AutoSize = false,
            Size = new Size(fieldW, UiScale.Px(24)),
            Location = new Point(padX, y),
            Font = AppFonts.Caption,
            ForeColor = AppColors.Error,
            TextAlign = ContentAlignment.MiddleLeft,
            UseMnemonic = false,
        };
        _pnlCard.Controls.Add(_lblError);
        y += _lblError.Height + UiScale.Px(8);

        // Nút Đăng nhập
        _btnLogin = new PrimaryButton
        {
            Size = new Size(fieldW, UiScale.Px(AppSpacing.ButtonHeight + 4)),
            Location = new Point(padX, y),
            Text = "Đăng nhập vào hệ thống",
        };
        _pnlCard.Controls.Add(_btnLogin);
        y += _btnLogin.Height + UiScale.Px(32);

        _pnlCard.Height = y;
        _pnlRight.Controls.Add(_pnlCard);

        Controls.Add(_pnlRight);
        Controls.Add(_pnlBrand);

        ResumeLayout(true);

        AcceptButton = _btnLogin;
        _pnlRight.Resize += (_, _) => CenterCard();
        _txtEmail.TextChanged += (_, _) => ClearFieldError(_txtEmail, _lblEmailError);
        _txtPassword.TextChanged += (_, _) => ClearFieldError(_txtPassword, _lblPasswordError);
        _chkShowPassword.CheckedChanged += (_, _) => _txtPassword.UseSystemPasswordChar = !_chkShowPassword.Checked;
        _btnLogin.Click += BtnLogin_Click;

        CenterCard();
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public AdminLoginResult? Result { get; private set; }

    private static TextField CreateField(
        Panel parent,
        string labelText,
        string placeholder,
        bool isPassword,
        int x,
        int width,
        ref int y,
        out Label lblError)
    {
        var lbl = new Label
        {
            AutoSize = true,
            Font = AppFonts.BodyBold,
            ForeColor = AppColors.TextPrimary,
            Text = labelText,
            Location = new Point(x, y),
            UseMnemonic = false,
        };
        parent.Controls.Add(lbl);
        y += lbl.PreferredHeight + UiScale.Px(6);

        var field = new TextField
        {
            Size = new Size(width, UiScale.Px(AppSpacing.InputHeight)),
            Location = new Point(x, y),
            PlaceholderText = placeholder,
            UseSystemPasswordChar = isPassword,
        };
        parent.Controls.Add(field);
        y += field.Height + UiScale.Px(3);

        lblError = new Label
        {
            AutoSize = false,
            Size = new Size(width, UiScale.Px(18)),
            Location = new Point(x, y),
            Font = AppFonts.Caption,
            ForeColor = AppColors.Error,
            UseMnemonic = false,
        };
        parent.Controls.Add(lblError);
        y += lblError.Height + UiScale.Px(6);

        return field;
    }

    private void PnlBrand_Paint(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        int w = _pnlBrand.Width;
        int h = _pnlBrand.Height;

        // Nền gradient từ AppColors.Primary sang tông xanh đậm hơn
        Color topColor = AppColors.Primary;
        Color bottomColor = Color.FromArgb(
            Math.Max(0, AppColors.Primary.R - 28),
            Math.Max(0, AppColors.Primary.G - 35),
            Math.Max(0, AppColors.Primary.B - 28));

        using (var brush = new LinearGradientBrush(new Rectangle(0, 0, w, h), topColor, bottomColor, 135f))
        {
            g.FillRectangle(brush, 0, 0, w, h);
        }

        // Các vòng tròn trang trí mờ ở nền
        using (var circleBrush = new SolidBrush(Color.FromArgb(22, 255, 255, 255)))
        {
            g.FillEllipse(circleBrush, -UiScale.Px(60), -UiScale.Px(60), UiScale.Px(220), UiScale.Px(220));
            g.FillEllipse(circleBrush, w - UiScale.Px(150), h - UiScale.Px(150), UiScale.Px(240), UiScale.Px(240));
            g.FillEllipse(circleBrush, UiScale.Px(210), UiScale.Px(120), UiScale.Px(90), UiScale.Px(90));
        }

        int leftMargin = UiScale.Px(36);
        int curY = UiScale.Px(54);

        // Vẽ biểu tượng ly trà sữa cách điệu
        int iconBox = UiScale.Px(64);
        using (var boxBrush = new SolidBrush(Color.FromArgb(38, 255, 255, 255)))
        using (var boxPath = CreateRoundedRect(new Rectangle(leftMargin, curY, iconBox, iconBox), UiScale.Px(16)))
        {
            g.FillPath(boxBrush, boxPath);
        }

        using (var pen = new Pen(Color.White, 2.5f))
        {
            int cx = leftMargin + iconBox / 2;
            int cy = curY + iconBox / 2;
            // Ống hút
            g.DrawLine(pen, cx + 4, cy - 18, cx + 10, cy - 26);
            // Nắp & thân ly
            g.DrawLine(pen, cx - 13, cy - 12, cx + 13, cy - 12);
            g.DrawPolygon(pen, new[]
            {
                new Point(cx - 11, cy - 12),
                new Point(cx + 11, cy - 12),
                new Point(cx + 8, cy + 16),
                new Point(cx - 8, cy + 16)
            });
            // Trân châu dưới đáy ly
            using var pearlBrush = new SolidBrush(Color.White);
            g.FillEllipse(pearlBrush, cx - 5, cy + 7, 4, 4);
            g.FillEllipse(pearlBrush, cx + 1, cy + 8, 4, 4);
            g.FillEllipse(pearlBrush, cx - 2, cy + 3, 4, 4);
        }

        curY += iconBox + UiScale.Px(24);

        // Tên thương hiệu
        using (var brandFont = new Font(AppFonts.Brand.FontFamily, 26f, FontStyle.Bold))
        using (var whiteBrush = new SolidBrush(Color.White))
        {
            g.DrawString("BobaShop", brandFont, whiteBrush, leftMargin - UiScale.Px(2), curY);
            curY += UiScale.Px(46);
        }

        using (var subFont = new Font(AppFonts.Body.FontFamily, 11.5f, FontStyle.Regular))
        using (var softWhite = new SolidBrush(Color.FromArgb(230, 255, 255, 255)))
        {
            var descRect = new RectangleF(leftMargin, curY, w - leftMargin * 2, UiScale.Px(64));
            g.DrawString("Cổng điều hành cửa hàng trà sữa.\nTheo dõi đơn hàng, pha chế và vận hành theo thời gian thực.", subFont, softWhite, descRect);
            curY += UiScale.Px(82);
        }

        // Đường kẻ phân cách mảnh
        using (var linePen = new Pen(Color.FromArgb(60, 255, 255, 255), 1f))
        {
            g.DrawLine(linePen, leftMargin, curY, w - leftMargin, curY);
            curY += UiScale.Px(24);
        }

        // Danh sách tính năng quản trị
        string[] features =
        {
            "✓  Tiếp nhận & cập nhật trạng thái đơn",
            "✓  Kiểm soát chi tiết topping, đường, đá",
            "✓  Quản lý thực đơn & khuyến mãi"
        };

        using var featFont = new Font(AppFonts.Body.FontFamily, 10.5f, FontStyle.Regular);
        using var featBrush = new SolidBrush(Color.FromArgb(245, 255, 255, 255));
        foreach (var item in features)
        {
            g.DrawString(item, featFont, featBrush, leftMargin, curY);
            curY += UiScale.Px(32);
        }

        // Footer nhỏ dưới cùng
        using var footFont = new Font(AppFonts.Caption.FontFamily, 9f, FontStyle.Regular);
        using var footBrush = new SolidBrush(Color.FromArgb(180, 255, 255, 255));
        g.DrawString("© 2026 BobaShop Management System", footFont, footBrush, leftMargin, h - UiScale.Px(36));
    }

    private void PnlCard_Paint(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var rect = new Rectangle(0, 0, _pnlCard.Width - 1, _pnlCard.Height - 1);
        using var path = CreateRoundedRect(rect, UiScale.Px(14));
        using var borderPen = new Pen(AppColors.Divider, 1f);
        g.DrawPath(borderPen, path);
    }

    private static GraphicsPath CreateRoundedRect(Rectangle bounds, int radius)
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

    private async void BtnLogin_Click(object? sender, EventArgs e)
    {
        var email = _txtEmail.Text.Trim();
        var password = _txtPassword.Text;

        var emailError = Validator.Email(email);
        var passwordError = Validator.Required(password, "mật khẩu");
        SetFieldError(_txtEmail, _lblEmailError, emailError);
        SetFieldError(_txtPassword, _lblPasswordError, passwordError);
        _lblError.Text = string.Empty;

        if (emailError is not null)
        {
            _txtEmail.FocusInput();
            return;
        }

        if (passwordError is not null)
        {
            _txtPassword.FocusInput();
            return;
        }

        SetBusy(true);
        try
        {
            var result = await _authService.LoginAsync(email, password);
            if (IsDisposed) return;

            if (!result.Success)
            {
                SetBusy(false);
                _lblError.Text = result.ErrorMessage ?? "Đăng nhập thất bại. Vui lòng thử lại.";
                _txtPassword.FocusInput();
                return;
            }

            Result = result;
            Close();
        }
        catch (Exception)
        {
            if (!IsDisposed)
            {
                _lblError.Text = "Không kết nối được máy chủ. Vui lòng thử lại.";
            }
        }
        finally
        {
            if (!IsDisposed)
            {
                SetBusy(false);
            }
        }
    }

    private static void SetFieldError(TextField field, Label lblError, string? error)
    {
        lblError.Text = error ?? string.Empty;
        field.HasError = error is not null;
    }

    private void ClearFieldError(TextField field, Label lblError)
    {
        SetFieldError(field, lblError, null);
        _lblError.Text = string.Empty;
    }

    private void SetBusy(bool busy)
    {
        _btnLogin.Enabled = !busy;
        _btnLogin.Text = busy ? "Đang xác thực..." : "Đăng nhập vào hệ thống";
        _txtEmail.Enabled = !busy;
        _txtPassword.Enabled = !busy;
        _chkShowPassword.Enabled = !busy;
        UseWaitCursor = busy;
    }

    private void CenterCard()
    {
        var x = Math.Max(0, (_pnlRight.ClientSize.Width - _pnlCard.Width) / 2);
        var y = Math.Max(0, (_pnlRight.ClientSize.Height - _pnlCard.Height) / 2);
        _pnlCard.Location = new Point(x, y);
    }
}