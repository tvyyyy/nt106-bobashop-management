using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace BobaShop.CustomerApp.Controls
{
    public class LightGlassPanel : Panel
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int Opacity { get; set; } = 45; // Độ đục thấp (0-255) giúp kính trong hơn hẳn

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color GlassColor { get; set; } = Color.White; // Tông kính trắng sáng nhẹ

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color BorderColor { get; set; } = Color.FromArgb(130, 255, 255, 255);

        public LightGlassPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width <= 2 || Height <= 2) return;

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            int alpha = Math.Clamp(Opacity, 0, 255);

            using (SolidBrush brush = new SolidBrush(Color.FromArgb(alpha, GlassColor)))
            using (Pen pen = new Pen(BorderColor, 1.5f))
            {
                e.Graphics.FillRectangle(brush, rect);
                e.Graphics.DrawRectangle(pen, rect);
            }
        }
    }
}