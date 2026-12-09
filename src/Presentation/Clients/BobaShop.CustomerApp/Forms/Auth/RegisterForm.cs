using System;
using System.ComponentModel;
using System.Windows.Forms;
using BobaShop.ClientNetworkLogic.Helpers;
using BobaShop.CustomerApp.Services;

namespace BobaShop.CustomerApp.Forms.Auth
{
    public partial class RegisterForm : Form
    {
        private readonly IAuthService _authService;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string? RegisteredEmail { get; private set; }

        public RegisterForm()
        {
            InitializeComponent();
            _authService = null!;
        }

        public RegisterForm(IAuthService authService) : this()
        {
            _authService = authService;

            AcceptButton = btnRegister;
            lnkLogin.LinkClicked += (_, _) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };
        }

        private void RegisterForm_Load(object sender, EventArgs e) { }

        private void lightGlassPanel1_Paint(object sender, PaintEventArgs e) { }

        private async void btnRegister_Click(object sender, EventArgs e)
        {
            if (_authService is null) return;

            var username = txtUsername.Text.Trim();
            var email = txtEmail.Text.Trim();
            var phone = btnSĐT.Text.Trim();
            var password = txtPassword.Text;

            var usernameError = Validator.Required(username, "tên đăng nhập");
            if (usernameError is not null)
            {
                MessageBox.Show(usernameError, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            var emailError = Validator.Email(email);
            if (emailError is not null)
            {
                MessageBox.Show(emailError, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            var phoneError = Validator.Required(phone, "số điện thoại");
            if (phoneError is not null)
            {
                MessageBox.Show(phoneError, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnSĐT.Focus();
                return;
            }

            var passwordError = Validator.Required(password, "mật khẩu");
            if (passwordError is not null)
            {
                MessageBox.Show(passwordError, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            SetBusy(true);

            try
            {
                // Đúng thứ tự của IAuthService: (fullName, email, phone, password)
                var result = await _authService.RegisterAsync(username, email, phone, password);
                if (IsDisposed) return;

                if (!result.Success)
                {
                    MessageBox.Show(result.ErrorMessage ?? "Đăng ký thất bại. Vui lòng thử lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                RegisteredEmail = email;
                MessageBox.Show("Đăng ký tài khoản thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            btnRegister.Enabled = !busy;
            btnRegister.Text = busy ? "Đang đăng ký..." : "ĐĂNG KÝ";
            txtEmail.Enabled = !busy;
            txtUsername.Enabled = !busy;
            btnSĐT.Enabled = !busy;
            txtPassword.Enabled = !busy;
            lnkLogin.Enabled = !busy;
            UseWaitCursor = busy;
        }
    }
}