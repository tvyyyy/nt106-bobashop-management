namespace BobaShop.CustomerApp.Forms.Auth
{
    partial class LoginForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            glassPanel1 = new BobaShop.CustomerApp.Controls.GlassPanel();
            txtPassword = new BobaShop.CustomerApp.Controls.RoundedTextBox();
            txtEmail = new BobaShop.CustomerApp.Controls.RoundedTextBox();
            btnLogin = new BobaShop.CustomerApp.Controls.RoundedButton();
            lnkRegister = new LinkLabel();
            lbltrueError = new Label();
            label2 = new Label();
            lblError = new Label();
            lnkForgotPassword = new LinkLabel();
            chkShowPassword = new CheckBox();
            label1 = new Label();
            glassPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // glassPanel1
            // 
            glassPanel1.BackColor = Color.Transparent;
            glassPanel1.Controls.Add(txtPassword);
            glassPanel1.Controls.Add(txtEmail);
            glassPanel1.Controls.Add(btnLogin);
            glassPanel1.Controls.Add(lnkRegister);
            glassPanel1.Controls.Add(lbltrueError);
            glassPanel1.Controls.Add(label2);
            glassPanel1.Controls.Add(lblError);
            glassPanel1.Controls.Add(lnkForgotPassword);
            glassPanel1.Controls.Add(chkShowPassword);
            glassPanel1.Controls.Add(label1);
            glassPanel1.GlassColor = Color.FromArgb(25, 35, 40);
            glassPanel1.Location = new Point(335, 132);
            glassPanel1.Name = "glassPanel1";
            glassPanel1.Size = new Size(491, 374);
            glassPanel1.TabIndex = 0;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.FromArgb(52, 63, 68);
            txtPassword.BorderColor = Color.FromArgb(140, 255, 255, 255);
            txtPassword.BorderRadius = 19;
            txtPassword.FillColor = Color.FromArgb(52, 63, 68);
            txtPassword.Location = new Point(47, 133);
            txtPassword.Name = "txtPassword";
            txtPassword.Padding = new Padding(16, 9, 16, 9);
            txtPassword.PlaceholderText = "Mật khẩu";
            txtPassword.Size = new Size(402, 49);
            txtPassword.TabIndex = 12;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.FromArgb(52, 63, 68);
            txtEmail.BorderColor = Color.FromArgb(140, 255, 255, 255);
            txtEmail.BorderRadius = 19;
            txtEmail.FillColor = Color.FromArgb(52, 63, 68);
            txtEmail.Location = new Point(47, 65);
            txtEmail.Name = "txtEmail";
            txtEmail.Padding = new Padding(16, 9, 16, 9);
            txtEmail.PlaceholderText = "Email";
            txtEmail.Size = new Size(402, 49);
            txtEmail.TabIndex = 11;
            txtEmail.UseSystemPasswordChar = false;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.White;
            btnLogin.BorderRadius = 21;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Be Vietnam Pro", 10F);
            btnLogin.ForeColor = Color.FromArgb(25, 35, 40);
            btnLogin.Location = new Point(112, 278);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(280, 42);
            btnLogin.TabIndex = 10;
            btnLogin.Text = "ĐĂNG NHẬP";
            btnLogin.UseVisualStyleBackColor = false;
            // 
            // lnkRegister
            // 
            lnkRegister.AutoSize = true;
            lnkRegister.LinkColor = Color.White;
            lnkRegister.Location = new Point(136, 325);
            lnkRegister.Name = "lnkRegister";
            lnkRegister.Size = new Size(229, 25);
            lnkRegister.TabIndex = 8;
            lnkRegister.TabStop = true;
            lnkRegister.Text = "Chưa có tài khoản? Đăng kí";
            // 
            // lbltrueError
            // 
            lbltrueError.AutoSize = true;
            lbltrueError.ForeColor = Color.Salmon;
            lbltrueError.Location = new Point(32, 386);
            lbltrueError.Name = "lbltrueError";
            lbltrueError.Size = new Size(110, 25);
            lbltrueError.TabIndex = 7;
            lbltrueError.Text = "màu salmon";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(47, 304);
            label2.Name = "label2";
            label2.Size = new Size(0, 25);
            label2.TabIndex = 6;
            // 
            // lblError
            // 
            lblError.AutoSize = true;
            lblError.ForeColor = Color.Salmon;
            lblError.Location = new Point(32, 295);
            lblError.Name = "lblError";
            lblError.Size = new Size(0, 25);
            lblError.TabIndex = 5;
            // 
            // lnkForgotPassword
            // 
            lnkForgotPassword.AutoSize = true;
            lnkForgotPassword.LinkColor = Color.White;
            lnkForgotPassword.Location = new Point(317, 198);
            lnkForgotPassword.Name = "lnkForgotPassword";
            lnkForgotPassword.Size = new Size(142, 25);
            lnkForgotPassword.TabIndex = 4;
            lnkForgotPassword.TabStop = true;
            lnkForgotPassword.Text = "Quên mật khẩu?";
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.ForeColor = Color.White;
            chkShowPassword.Location = new Point(44, 198);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(153, 29);
            chkShowPassword.TabIndex = 3;
            chkShowPassword.Text = "Hiện mật khẩu";
            chkShowPassword.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Be Vietnam Pro", 15F);
            label1.ForeColor = Color.White;
            label1.Location = new Point(199, 9);
            label1.Name = "label1";
            label1.Size = new Size(105, 41);
            label1.TabIndex = 0;
            label1.Text = "LOGIN";
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1193, 633);
            Controls.Add(glassPanel1);
            DoubleBuffered = true;
            Name = "LoginForm";
            Text = "LoginForm";
            Load += LoginForm_Load;
            glassPanel1.ResumeLayout(false);
            glassPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Controls.GlassPanel glassPanel1;
        private LinkLabel lnkForgotPassword;
        private CheckBox chkShowPassword;
        private Label label1;
        private LinkLabel lnkRegister;
        private Label lbltrueError;
        private Label label2;
        private Label lblError;
        private Controls.RoundedButton btnLogin;
        private Controls.RoundedTextBox txtPassword;
        private Controls.RoundedTextBox txtEmail;
    }
}