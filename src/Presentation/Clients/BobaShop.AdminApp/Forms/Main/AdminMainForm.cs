using System;
using System.Drawing;
using System.Windows.Forms;
using BobaShop.AdminApp.Forms.Orders;
using BobaShop.AdminApp.Services;

namespace BobaShop.AdminApp.Forms.Main
{
    public partial class AdminMainForm : Form
    {
        private readonly AdminLoginResult? _session;
        private Form? _activeChildForm;

        public AdminMainForm()
        {
            InitializeComponent();
            BindEvents();
        }

        public AdminMainForm(AdminLoginResult session) : this()
        {
            _session = session;
            var displayName = string.IsNullOrWhiteSpace(session.FullName) ? session.Email : session.FullName;
            if (!string.IsNullOrWhiteSpace(displayName))
            {
                lblAccount.Text = displayName;
            }
            LayoutAccountRight();

            // Mở mặc định màn hình Quản lý đơn hàng ngay khi vào AdminMainForm
            OpenOrdersView();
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

            lnkOrders.LinkClicked += (_, _) => OpenOrdersView();

            lnkLogout.LinkClicked += (_, _) =>
            {
                LoggedOut = true;
                Close();
            };

            LayoutAccountRight();
        }

        private void OpenOrdersView()
        {
            if (_activeChildForm is AdminOrdersForm) return;

            _activeChildForm?.Close();
            _activeChildForm?.Dispose();

            // Lấy token từ _session (hỗ trợ cả Token hoặc AccessToken)
            string? token = _session?.GetType().GetProperty("Token")?.GetValue(_session) as string
                         ?? _session?.GetType().GetProperty("AccessToken")?.GetValue(_session) as string;

            var ordersForm = new AdminOrdersForm(token)
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };

            // Nếu trong Designer bạn đặt tên vùng chứa là pnlContent thì dùng pnlContent.Controls
            // Nếu chưa tạo Panel riêng, có thể add thẳng vào this.Controls (nhớ BringToFront)
            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(ordersForm);
            ordersForm.Show();
            _activeChildForm = ordersForm;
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