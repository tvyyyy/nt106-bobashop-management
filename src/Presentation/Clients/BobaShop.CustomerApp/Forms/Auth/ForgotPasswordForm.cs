using System;
using System.ComponentModel;
using System.Windows.Forms;
using BobaShop.ClientNetworkLogic.Helpers;
using BobaShop.CustomerApp.Services;

namespace BobaShop.CustomerApp.Forms.Auth
{
    public partial class ForgotPasswordForm : Form
    {
        private readonly IAuthService _authService;
        private readonly System.Windows.Forms.Timer _otpCooldownTimer;
        private int _cooldownSeconds;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string? ResetEmail { get; private set; }

        public ForgotPasswordForm()
        {
            InitializeComponent();
            _authService = null!;
            _otpCooldownTimer = new System.Windows.Forms.Timer { Interval = 1000 };
        }

        public ForgotPasswordForm(IAuthService authService, string? prefillEmail = null) : this()
        {
            _authService = authService;

            if (!string.IsNullOrWhiteSpace(prefillEmail))
            {
                txtEmail.Text = prefillEmail.Trim();
            }

            AcceptButton = btnResetPassword;

            // Nút gửi OTP trên Designer của bạn đang tên là btnSubmit
            btnSubmit.Click += BtnSendOtp_Click;
            btnResetPassword.Click += BtnResetPassword_Click;

            lnkBackToLogin.LinkClicked += (_, _) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            _otpCooldownTimer.Tick += (_, _) =>
            {
                _cooldownSeconds--;
                if (_cooldownSeconds <= 0)
                {
                    _otpCooldownTimer.Stop();
                    btnSubmit.Enabled = true;
                    btnSubmit.Text = "Gửi OTP";
                }
                else
                {
                    btnSubmit.Text = $"{_cooldownSeconds}s";
                }
            };
        }

        private async void BtnSendOtp_Click(object? sender, EventArgs e)
        {
            if (_authService is null) return;

            var email = txtEmail.Text.Trim();
            var emailError = Validator.Email(email);
            if (emailError is not null)
            {
                MessageBox.Show(emailError, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            btnSubmit.Enabled = false;
            btnSubmit.Text = "Đang gửi...";

            try
            {
                var result = await _authService.SendPasswordResetCodeAsync(email);
                if (IsDisposed) return;

                if (!result.Success)
                {
                    MessageBox.Show(result.ErrorMessage ?? "Gửi mã OTP thất bại. Vui lòng thử lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    btnSubmit.Enabled = true;
                    btnSubmit.Text = "Gửi OTP";
                    return;
                }

                MessageBox.Show("Đã gửi mã OTP tới email của bạn. Vui lòng kiểm tra hộp thư (kể cả mục Spam)!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtReset.Focus();

                _cooldownSeconds = 60;
                _otpCooldownTimer.Start();
            }
            catch (Exception)
            {
                if (!IsDisposed)
                {
                    MessageBox.Show("Không kết nối được máy chủ. Vui lòng thử lại.", "Lỗi mạng", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    btnSubmit.Enabled = true;
                    btnSubmit.Text = "Gửi OTP";
                }
            }
        }

        private async void BtnResetPassword_Click(object? sender, EventArgs e)
        {
            if (_authService is null) return;

            var email = txtEmail.Text.Trim();
            var otp = txtReset.Text.Trim();
            var newPassword = txtNewPassword.Text;

            var emailError = Validator.Email(email);
            if (emailError is not null)
            {
                MessageBox.Show(emailError, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            var otpError = Validator.Required(otp, "mã OTP");
            if (otpError is not null)
            {
                MessageBox.Show(otpError, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtReset.Focus();
                return;
            }

            var passError = Validator.Required(newPassword, "mật khẩu mới");
            if (passError is not null)
            {
                MessageBox.Show(passError, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNewPassword.Focus();
                return;
            }

            SetBusy(true);

            try
            {
                var result = await _authService.ResetPasswordAsync(email, otp, newPassword);
                if (IsDisposed) return;

                if (!result.Success)
                {
                    MessageBox.Show(result.ErrorMessage ?? "Mã OTP không hợp lệ hoặc đã hết hạn.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                ResetEmail = email;
                MessageBox.Show("Đặt lại mật khẩu thành công! Vui lòng đăng nhập bằng mật khẩu mới.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception)
            {
                if (!IsDisposed)
                {
                    MessageBox.Show("Không kết nối được máy chủ. Vui lòng thử lại.", "Lỗi mạng", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void SetBusy(bool busy)
        {
            btnResetPassword.Enabled = !busy;
            btnResetPassword.Text = busy ? "Đang xử lý..." : "ĐẶT LẠI MẬT KHẨU";
            txtEmail.Enabled = !busy;
            txtReset.Enabled = !busy;
            txtNewPassword.Enabled = !busy;
            lnkBackToLogin.Enabled = !busy;
            UseWaitCursor = busy;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _otpCooldownTimer.Stop();
            _otpCooldownTimer.Dispose();
            base.OnFormClosed(e);
        }

        private void lightGlassPanel1_Paint(object sender, PaintEventArgs e) { }

        // Giữ lại hàm trống này để khớp với dòng 168 trong ForgotPasswordForm.Designer.cs
        private void btnSubmit_Click(object sender, EventArgs e) { }

        private void txtOtp_Click(object sender, EventArgs e)
        {

        }
    }
}