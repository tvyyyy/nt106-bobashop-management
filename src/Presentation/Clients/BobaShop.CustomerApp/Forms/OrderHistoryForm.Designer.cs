#nullable enable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace BobaShop.CustomerApp.Forms
{
    partial class OrderHistoryForm
    {
        private System.ComponentModel.IContainer? components = null;

        private Panel pnlHeader = null!;
        private Button btnBack = null!;
        private Label lblTitle = null!;

        private Panel pnlBody = null!;
        private Panel pnlLeftCard = null!;
        private Panel pnlSearchWrap = null!;
        private TextBox txtSearchOrder = null!;
        private Panel pnlFilterRow = null!;
        private ComboBox cboStatusFilter = null!;
        private ComboBox cboDateFilter = null!;
        private Label lblOrderCount = null!;
        private FlowLayoutPanel flpOrders = null!;

        private Panel pnlRightColumn = null!;
        private Panel pnlSummaryCard = null!;
        private Label lblOrderIdCaption = null!;
        private Label lblOrderIdValue = null!;
        private Label lblOrderDateCaption = null!;
        private Label lblOrderDateValue = null!;
        private Label lblOrderTypeCaption = null!;
        private Label lblOrderTypeValue = null!;
        private Label lblStatusCaption = null!;
        private Label lblStatusBadge = null!;
        private Label lblPaymentCaption = null!;
        private Label lblPaymentValue = null!;
        private Label lblTotalCaption = null!;
        private Label lblTotalValue = null!;
        private Label lblPriceBreakdown = null!;

        private Panel pnlItemsCard = null!;
        private Label lblItemsHeader = null!;
        private FlowLayoutPanel flpOrderItems = null!;

        private Panel pnlBottomActions = null!;
        private Button btnRefresh = null!;
        private Button btnReorder = null!;
        private Button btnCancelOrder = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblTitle = new Label();
            btnBack = new Button();

            pnlBody = new Panel();
            pnlLeftCard = new Panel();
            pnlSearchWrap = new Panel();
            txtSearchOrder = new TextBox();
            pnlFilterRow = new Panel();
            cboStatusFilter = new ComboBox();
            cboDateFilter = new ComboBox();
            lblOrderCount = new Label();
            flpOrders = new FlowLayoutPanel();

            pnlRightColumn = new Panel();
            pnlSummaryCard = new Panel();
            lblOrderIdCaption = new Label();
            lblOrderIdValue = new Label();
            lblOrderDateCaption = new Label();
            lblOrderDateValue = new Label();
            lblOrderTypeCaption = new Label();
            lblOrderTypeValue = new Label();
            lblStatusCaption = new Label();
            lblStatusBadge = new Label();
            lblPaymentCaption = new Label();
            lblPaymentValue = new Label();
            lblTotalCaption = new Label();
            lblTotalValue = new Label();
            lblPriceBreakdown = new Label();

            pnlItemsCard = new Panel();
            lblItemsHeader = new Label();
            flpOrderItems = new FlowLayoutPanel();

            pnlBottomActions = new Panel();
            btnRefresh = new Button();
            btnReorder = new Button();
            btnCancelOrder = new Button();

            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlLeftCard.SuspendLayout();
            pnlSearchWrap.SuspendLayout();
            pnlFilterRow.SuspendLayout();
            pnlRightColumn.SuspendLayout();
            pnlSummaryCard.SuspendLayout();
            pnlItemsCard.SuspendLayout();
            pnlBottomActions.SuspendLayout();
            SuspendLayout();

            // pnlHeader
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(btnBack);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1160, 62);
            pnlHeader.TabIndex = 0;

            // btnBack
            btnBack.BackColor = Color.White;
            btnBack.Cursor = Cursors.Hand;
            btnBack.Dock = DockStyle.Left;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = CustomerFonts.Create(16F, FontStyle.Bold);
            btnBack.ForeColor = Color.FromArgb(40, 40, 40);
            btnBack.Location = new Point(0, 0);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(56, 62);
            btnBack.TabIndex = 0;
            btnBack.Text = "‹";
            btnBack.UseVisualStyleBackColor = false;

            // lblTitle
            lblTitle.BackColor = Color.FromArgb(224, 240, 212);
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = CustomerFonts.Create(18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(28, 32, 36);
            lblTitle.Location = new Point(56, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Padding = new Padding(0, 0, 56, 0);
            lblTitle.Size = new Size(1104, 62);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "LỊCH SỬ MUA HÀNG";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // pnlBody
            pnlBody.BackColor = Color.FromArgb(245, 246, 248);
            pnlBody.Controls.Add(pnlRightColumn);
            pnlBody.Controls.Add(pnlLeftCard);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(0, 62);
            pnlBody.Name = "pnlBody";
            pnlBody.Padding = new Padding(16);
            pnlBody.Size = new Size(1160, 658);
            pnlBody.TabIndex = 1;

            // pnlLeftCard
            pnlLeftCard.BackColor = Color.White;
            pnlLeftCard.Controls.Add(flpOrders);
            pnlLeftCard.Controls.Add(pnlSearchWrap);
            pnlLeftCard.Dock = DockStyle.Left;
            pnlLeftCard.Location = new Point(16, 16);
            pnlLeftCard.Name = "pnlLeftCard";
            pnlLeftCard.Padding = new Padding(1);
            pnlLeftCard.Size = new Size(370, 626);
            pnlLeftCard.TabIndex = 0;

            // pnlSearchWrap
            pnlSearchWrap.BackColor = Color.White;
            pnlSearchWrap.Controls.Add(lblOrderCount);
            pnlSearchWrap.Controls.Add(pnlFilterRow);
            pnlSearchWrap.Controls.Add(txtSearchOrder);
            pnlSearchWrap.Dock = DockStyle.Top;
            pnlSearchWrap.Location = new Point(1, 1);
            pnlSearchWrap.Name = "pnlSearchWrap";
            pnlSearchWrap.Padding = new Padding(12, 12, 12, 8);
            pnlSearchWrap.Size = new Size(368, 124);
            pnlSearchWrap.TabIndex = 0;

            // txtSearchOrder
            txtSearchOrder.BackColor = Color.FromArgb(249, 250, 251);
            txtSearchOrder.BorderStyle = BorderStyle.FixedSingle;
            txtSearchOrder.Dock = DockStyle.Top;
            txtSearchOrder.Font = CustomerFonts.Create(9.8F);
            txtSearchOrder.Location = new Point(12, 12);
            txtSearchOrder.Name = "txtSearchOrder";
            txtSearchOrder.PlaceholderText = "Nhập mã đơn để tìm (vd: 1047)...";
            txtSearchOrder.Size = new Size(344, 30);
            txtSearchOrder.TabIndex = 0;

            // pnlFilterRow
            pnlFilterRow.Controls.Add(cboDateFilter);
            pnlFilterRow.Controls.Add(cboStatusFilter);
            pnlFilterRow.Dock = DockStyle.Top;
            pnlFilterRow.Location = new Point(12, 42);
            pnlFilterRow.Name = "pnlFilterRow";
            pnlFilterRow.Padding = new Padding(0, 8, 0, 0);
            pnlFilterRow.Size = new Size(344, 42);
            pnlFilterRow.TabIndex = 1;

            // cboStatusFilter
            cboStatusFilter.Dock = DockStyle.Left;
            cboStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatusFilter.Font = CustomerFonts.Create(9.2F);
            cboStatusFilter.FormattingEnabled = true;
            cboStatusFilter.Items.AddRange(new object[]
            {
                "Tất cả trạng thái",
                "Chờ xác nhận",
                "Đang pha chế",
                "Đã hoàn thành",
                "Đã hủy"
            });
            cboStatusFilter.Location = new Point(0, 8);
            cboStatusFilter.Name = "cboStatusFilter";
            cboStatusFilter.Size = new Size(176, 28);
            cboStatusFilter.TabIndex = 0;

            // cboDateFilter
            cboDateFilter.Dock = DockStyle.Right;
            cboDateFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDateFilter.Font = CustomerFonts.Create(9.2F);
            cboDateFilter.FormattingEnabled = true;
            cboDateFilter.Items.AddRange(new object[]
            {
                "Tất cả thời gian",
                "Hôm nay",
                "7 ngày qua",
                "30 ngày qua"
            });
            cboDateFilter.Location = new Point(184, 8);
            cboDateFilter.Name = "cboDateFilter";
            cboDateFilter.Size = new Size(160, 28);
            cboDateFilter.TabIndex = 1;

            // lblOrderCount
            lblOrderCount.Dock = DockStyle.Bottom;
            lblOrderCount.Font = CustomerFonts.Create(8.8F, FontStyle.Bold);
            lblOrderCount.ForeColor = Color.FromArgb(100, 105, 112);
            lblOrderCount.Location = new Point(12, 92);
            lblOrderCount.Name = "lblOrderCount";
            lblOrderCount.Size = new Size(344, 24);
            lblOrderCount.TabIndex = 2;
            lblOrderCount.Text = "0 đơn hàng";
            lblOrderCount.TextAlign = ContentAlignment.MiddleLeft;

            // flpOrders
            flpOrders.AutoScroll = true;
            flpOrders.BackColor = Color.White;
            flpOrders.Dock = DockStyle.Fill;
            flpOrders.FlowDirection = FlowDirection.TopDown;
            flpOrders.Location = new Point(1, 125);
            flpOrders.Margin = new Padding(0);
            flpOrders.Name = "flpOrders";
            flpOrders.Size = new Size(368, 500);
            flpOrders.TabIndex = 1;
            flpOrders.WrapContents = false;

            // pnlRightColumn
            pnlRightColumn.BackColor = Color.FromArgb(245, 246, 248);
            pnlRightColumn.Controls.Add(pnlItemsCard);
            pnlRightColumn.Controls.Add(pnlSummaryCard);
            pnlRightColumn.Controls.Add(pnlBottomActions);
            pnlRightColumn.Dock = DockStyle.Fill;
            pnlRightColumn.Location = new Point(386, 16);
            pnlRightColumn.Name = "pnlRightColumn";
            pnlRightColumn.Padding = new Padding(16, 0, 0, 0);
            pnlRightColumn.Size = new Size(758, 626);
            pnlRightColumn.TabIndex = 1;

            // pnlSummaryCard
            pnlSummaryCard.BackColor = Color.White;
            pnlSummaryCard.Controls.Add(lblPriceBreakdown);
            pnlSummaryCard.Controls.Add(lblTotalValue);
            pnlSummaryCard.Controls.Add(lblTotalCaption);
            pnlSummaryCard.Controls.Add(lblPaymentValue);
            pnlSummaryCard.Controls.Add(lblPaymentCaption);
            pnlSummaryCard.Controls.Add(lblStatusBadge);
            pnlSummaryCard.Controls.Add(lblStatusCaption);
            pnlSummaryCard.Controls.Add(lblOrderTypeValue);
            pnlSummaryCard.Controls.Add(lblOrderTypeCaption);
            pnlSummaryCard.Controls.Add(lblOrderDateValue);
            pnlSummaryCard.Controls.Add(lblOrderDateCaption);
            pnlSummaryCard.Controls.Add(lblOrderIdValue);
            pnlSummaryCard.Controls.Add(lblOrderIdCaption);
            pnlSummaryCard.Dock = DockStyle.Top;
            pnlSummaryCard.Location = new Point(16, 0);
            pnlSummaryCard.Name = "pnlSummaryCard";
            pnlSummaryCard.Size = new Size(742, 162);
            pnlSummaryCard.TabIndex = 0;

            // Row 1: Order ID & CreatedAt
            lblOrderIdCaption.AutoSize = true;
            lblOrderIdCaption.Font = CustomerFonts.Create(9.5F);
            lblOrderIdCaption.ForeColor = Color.FromArgb(100, 105, 112);
            lblOrderIdCaption.Location = new Point(22, 18);
            lblOrderIdCaption.Name = "lblOrderIdCaption";
            lblOrderIdCaption.Text = "Mã đơn hàng:";

            lblOrderIdValue.AutoSize = true;
            lblOrderIdValue.Font = CustomerFonts.Create(10.5F, FontStyle.Bold);
            lblOrderIdValue.ForeColor = Color.FromArgb(28, 32, 36);
            lblOrderIdValue.Location = new Point(134, 16);
            lblOrderIdValue.Name = "lblOrderIdValue";
            lblOrderIdValue.Text = "--";

            lblOrderDateCaption.AutoSize = true;
            lblOrderDateCaption.Font = CustomerFonts.Create(9.5F);
            lblOrderDateCaption.ForeColor = Color.FromArgb(100, 105, 112);
            lblOrderDateCaption.Location = new Point(370, 18);
            lblOrderDateCaption.Name = "lblOrderDateCaption";
            lblOrderDateCaption.Text = "Ngày đặt:";

            lblOrderDateValue.AutoSize = true;
            lblOrderDateValue.Font = CustomerFonts.Create(9.8F);
            lblOrderDateValue.ForeColor = Color.FromArgb(28, 32, 36);
            lblOrderDateValue.Location = new Point(470, 17);
            lblOrderDateValue.Name = "lblOrderDateValue";
            lblOrderDateValue.Text = "--";

            // Row 2: OrderType & Status
            lblOrderTypeCaption.AutoSize = true;
            lblOrderTypeCaption.Font = CustomerFonts.Create(9.5F);
            lblOrderTypeCaption.ForeColor = Color.FromArgb(100, 105, 112);
            lblOrderTypeCaption.Location = new Point(22, 56);
            lblOrderTypeCaption.Name = "lblOrderTypeCaption";
            lblOrderTypeCaption.Text = "Hình thức:";

            lblOrderTypeValue.AutoSize = true;
            lblOrderTypeValue.Font = CustomerFonts.Create(9.8F, FontStyle.Bold);
            lblOrderTypeValue.ForeColor = Color.FromArgb(28, 32, 36);
            lblOrderTypeValue.Location = new Point(134, 55);
            lblOrderTypeValue.Name = "lblOrderTypeValue";
            lblOrderTypeValue.Text = "--";

            lblStatusCaption.AutoSize = true;
            lblStatusCaption.Font = CustomerFonts.Create(9.5F);
            lblStatusCaption.ForeColor = Color.FromArgb(100, 105, 112);
            lblStatusCaption.Location = new Point(370, 56);
            lblStatusCaption.Name = "lblStatusCaption";
            lblStatusCaption.Text = "Trạng thái:";

            lblStatusBadge.BackColor = Color.FromArgb(235, 235, 235);
            lblStatusBadge.Font = CustomerFonts.Create(9F, FontStyle.Bold);
            lblStatusBadge.ForeColor = Color.FromArgb(90, 95, 102);
            lblStatusBadge.Location = new Point(470, 50);
            lblStatusBadge.Name = "lblStatusBadge";
            lblStatusBadge.Size = new Size(148, 30);
            lblStatusBadge.Text = "Chưa có đơn";
            lblStatusBadge.TextAlign = ContentAlignment.MiddleCenter;

            // Row 3: Payment & Total
            lblPaymentCaption.AutoSize = true;
            lblPaymentCaption.Font = CustomerFonts.Create(9.5F);
            lblPaymentCaption.ForeColor = Color.FromArgb(100, 105, 112);
            lblPaymentCaption.Location = new Point(22, 98);
            lblPaymentCaption.Name = "lblPaymentCaption";
            lblPaymentCaption.Text = "Thanh toán:";

            lblPaymentValue.AutoSize = true;
            lblPaymentValue.Font = CustomerFonts.Create(9.5F);
            lblPaymentValue.ForeColor = Color.FromArgb(28, 32, 36);
            lblPaymentValue.Location = new Point(134, 98);
            lblPaymentValue.Name = "lblPaymentValue";
            lblPaymentValue.Text = "--";

            lblTotalCaption.AutoSize = true;
            lblTotalCaption.Font = CustomerFonts.Create(9.5F);
            lblTotalCaption.ForeColor = Color.FromArgb(100, 105, 112);
            lblTotalCaption.Location = new Point(370, 98);
            lblTotalCaption.Name = "lblTotalCaption";
            lblTotalCaption.Text = "Tổng tiền:";

            lblTotalValue.AutoSize = true;
            lblTotalValue.Font = CustomerFonts.Create(12.5F, FontStyle.Bold);
            lblTotalValue.ForeColor = Color.FromArgb(30, 110, 42);
            lblTotalValue.Location = new Point(470, 92);
            lblTotalValue.Name = "lblTotalValue";
            lblTotalValue.Text = "0 ₫";

            lblPriceBreakdown.AutoSize = true;
            lblPriceBreakdown.Font = CustomerFonts.Create(8.5F);
            lblPriceBreakdown.ForeColor = Color.FromArgb(110, 115, 122);
            lblPriceBreakdown.Location = new Point(470, 126);
            lblPriceBreakdown.Name = "lblPriceBreakdown";
            lblPriceBreakdown.Text = string.Empty;

            // pnlItemsCard
            pnlItemsCard.BackColor = Color.FromArgb(236, 238, 241);
            pnlItemsCard.Controls.Add(flpOrderItems);
            pnlItemsCard.Controls.Add(lblItemsHeader);
            pnlItemsCard.Dock = DockStyle.Fill;
            pnlItemsCard.Location = new Point(16, 162);
            pnlItemsCard.Name = "pnlItemsCard";
            pnlItemsCard.Padding = new Padding(1, 2, 1, 2);
            pnlItemsCard.Size = new Size(742, 396);
            pnlItemsCard.TabIndex = 1;

            // lblItemsHeader
            lblItemsHeader.BackColor = Color.White;
            lblItemsHeader.Dock = DockStyle.Top;
            lblItemsHeader.Font = CustomerFonts.Create(10.5F, FontStyle.Bold);
            lblItemsHeader.ForeColor = Color.FromArgb(28, 32, 36);
            lblItemsHeader.Location = new Point(1, 2);
            lblItemsHeader.Name = "lblItemsHeader";
            lblItemsHeader.Padding = new Padding(18, 0, 0, 0);
            lblItemsHeader.Size = new Size(740, 46);
            lblItemsHeader.TabIndex = 0;
            lblItemsHeader.Text = "Chi tiết món đã đặt";
            lblItemsHeader.TextAlign = ContentAlignment.MiddleLeft;

            // flpOrderItems
            flpOrderItems.AutoScroll = true;
            flpOrderItems.BackColor = Color.FromArgb(236, 238, 241);
            flpOrderItems.Dock = DockStyle.Fill;
            flpOrderItems.FlowDirection = FlowDirection.TopDown;
            flpOrderItems.Location = new Point(1, 48);
            flpOrderItems.Margin = new Padding(0);
            flpOrderItems.Name = "flpOrderItems";
            flpOrderItems.Size = new Size(740, 346);
            flpOrderItems.TabIndex = 1;
            flpOrderItems.WrapContents = false;

            // pnlBottomActions
            pnlBottomActions.BackColor = Color.FromArgb(245, 246, 248);
            pnlBottomActions.Controls.Add(btnCancelOrder);
            pnlBottomActions.Controls.Add(btnReorder);
            pnlBottomActions.Controls.Add(btnRefresh);
            pnlBottomActions.Dock = DockStyle.Bottom;
            pnlBottomActions.Location = new Point(16, 558);
            pnlBottomActions.Name = "pnlBottomActions";
            pnlBottomActions.Size = new Size(742, 68);
            pnlBottomActions.TabIndex = 2;

            // btnRefresh
            btnRefresh.BackColor = Color.White;
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(215, 218, 224);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = CustomerFonts.Create(9.5F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.FromArgb(40, 44, 50);
            btnRefresh.Location = new Point(0, 14);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(150, 46);
            btnRefresh.TabIndex = 0;
            btnRefresh.Text = "↻  Làm mới";
            btnRefresh.UseVisualStyleBackColor = false;

            // btnReorder
            btnReorder.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnReorder.BackColor = Color.FromArgb(76, 175, 80);
            btnReorder.Cursor = Cursors.Hand;
            btnReorder.FlatAppearance.BorderSize = 0;
            btnReorder.FlatStyle = FlatStyle.Flat;
            btnReorder.Font = CustomerFonts.Create(9.5F, FontStyle.Bold);
            btnReorder.ForeColor = Color.White;
            btnReorder.Location = new Point(404, 14);
            btnReorder.Name = "btnReorder";
            btnReorder.Size = new Size(180, 46);
            btnReorder.TabIndex = 1;
            btnReorder.Text = "🛒  Đặt lại đơn này";
            btnReorder.UseVisualStyleBackColor = false;

            // btnCancelOrder
            btnCancelOrder.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCancelOrder.BackColor = Color.FromArgb(235, 87, 78);
            btnCancelOrder.Cursor = Cursors.Hand;
            btnCancelOrder.FlatAppearance.BorderSize = 0;
            btnCancelOrder.FlatStyle = FlatStyle.Flat;
            btnCancelOrder.Font = CustomerFonts.Create(9.5F, FontStyle.Bold);
            btnCancelOrder.ForeColor = Color.White;
            btnCancelOrder.Location = new Point(596, 14);
            btnCancelOrder.Name = "btnCancelOrder";
            btnCancelOrder.Size = new Size(146, 46);
            btnCancelOrder.TabIndex = 2;
            btnCancelOrder.Text = "✕  Hủy đơn";
            btnCancelOrder.UseVisualStyleBackColor = false;

            // OrderHistoryForm
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(245, 246, 248);
            ClientSize = new Size(1160, 720);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            MinimumSize = new Size(960, 600);
            Name = "OrderHistoryForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Lịch sử mua hàng - BobaShop";

            pnlHeader.ResumeLayout(false);
            pnlBody.ResumeLayout(false);
            pnlLeftCard.ResumeLayout(false);
            pnlSearchWrap.ResumeLayout(false);
            pnlSearchWrap.PerformLayout();
            pnlFilterRow.ResumeLayout(false);
            pnlRightColumn.ResumeLayout(false);
            pnlSummaryCard.ResumeLayout(false);
            pnlSummaryCard.PerformLayout();
            pnlItemsCard.ResumeLayout(false);
            pnlBottomActions.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
