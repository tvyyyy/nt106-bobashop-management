using System;
using System.Drawing;
using System.Windows.Forms;
using BobaShop.AdminApp.Forms.Orders;
using BobaShop.AdminApp.Services;
using Font = System.Drawing.Font;

namespace BobaShop.AdminApp.Forms.Main
{
    public partial class AdminMainForm : Form
    {
        private readonly AdminLoginResult? _session;

        // Constructor mặc định giúp WinForms Designer mở xem/kéo thả trực tiếp
        public AdminMainForm()
        {
            InitializeComponent();
            BindEvents();
        }

        // Constructor nhận thông tin phiên đăng nhập khi chạy app thật
        public AdminMainForm(AdminLoginResult session) : this()
        {
            _session = session;
            var displayName = string.IsNullOrWhiteSpace(session.FullName) ? session.Email : session.FullName;
            if (!string.IsNullOrWhiteSpace(displayName))
            {
                lblAccount.Text = displayName;
            }
            LayoutAccountRight();
        }

        public bool LoggedOut { get; private set; }

        private void BindEvents()
        {
            pnlHeader.Paint += (_, e) =>
            {
                using var pen = new Pen(Color.FromArgb(228, 231, 236));
                int y = pnlHeader.ClientSize.Height - 1;
                e.Graphics.DrawLine(pen, 0, y, pnlHeader.ClientSize.Width, y);
            };

            pnlHeader.Resize += (_, _) => LayoutAccountRight();

            lnkOrders.LinkClicked += (_, _) =>
            {
                using var frm = new AdminOrdersForm();
                frm.ShowDialog(this);
            };

            lnkLogout.LinkClicked += (_, _) =>
            {
                LoggedOut = true;
                Close();
            };

            LayoutAccountRight();
        }

        private void LayoutAccountRight()
        {
            int h = pnlHeader.ClientSize.Height;
            int rightMargin = 28;

            lnkLogout.Location = new Point(
                pnlHeader.ClientSize.Width - rightMargin - lnkLogout.PreferredWidth,
                (h - lnkLogout.PreferredHeight) / 2);

            lblAccount.Location = new Point(
                lnkLogout.Left - 20 - lblAccount.PreferredWidth,
                (h - lblAccount.PreferredHeight) / 2);
        }
    }
}