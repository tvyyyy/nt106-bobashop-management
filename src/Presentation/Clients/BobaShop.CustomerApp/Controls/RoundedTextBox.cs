using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace BobaShop.CustomerApp.Controls
{
    [DefaultEvent("TextChanged")]
    public class RoundedTextBox : UserControl
    {
        private readonly TextBox _innerTextBox = new TextBox();

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(18)]
        public int BorderRadius { get; set; } = 18;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color BorderColor { get; set; } = Color.FromArgb(140, 255, 255, 255);

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color FillColor { get; set; } = Color.FromArgb(52, 63, 68);

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public bool UseSystemPasswordChar
        {
            get => _innerTextBox.UseSystemPasswordChar;
            set => _innerTextBox.UseSystemPasswordChar = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string PlaceholderText
        {
            get => _innerTextBox.PlaceholderText;
            set => _innerTextBox.PlaceholderText = value;
        }

        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public override string Text
        {
            get => _innerTextBox.Text;
            set => _innerTextBox.Text = value;
        }

        public RoundedTextBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            Size = new Size(280, 38);
            Padding = new Padding(16, 9, 16, 9);
            BackColor = FillColor;

            _innerTextBox.BorderStyle = BorderStyle.None;
            _innerTextBox.BackColor = FillColor;
            _innerTextBox.ForeColor = Color.White;
            _innerTextBox.Font = CustomerFonts.Body;
            _innerTextBox.TextChanged += (s, e) => OnTextChanged(e);

            Controls.Add(_innerTextBox);
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            if (!Controls.Contains(_innerTextBox)) return;

            int height = _innerTextBox.PreferredHeight;
            int inset = Math.Min(Padding.Left, ClientSize.Width / 2);
            _innerTextBox.SetBounds(inset, Math.Max(0, (ClientSize.Height - height) / 2),
                ClientSize.Width - 2 * inset, height);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);

            using (GraphicsPath path = GetRoundedPath(rect, BorderRadius))
            using (SolidBrush brush = new SolidBrush(FillColor))
            using (Pen pen = new Pen(BorderColor, 1.2f))
            {
                Region = new Region(GetRoundedPath(new Rectangle(0, 0, Width, Height), BorderRadius));
                e.Graphics.FillPath(brush, path);
                e.Graphics.DrawPath(pen, path);
            }
        }

        private GraphicsPath GetRoundedPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;
            if (d > rect.Height) d = rect.Height;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
