namespace BobaShop.CustomerApp.Forms;

internal static class OrderDialogLayout
{
    public static void Configure(Form dialog)
    {
        dialog.ControlBox = true;
        dialog.MinimizeBox = false;
        dialog.AutoScroll = true;
        dialog.Load += (_, _) =>
        {
            // Keep the native close button on screen after WinForms scales the dialog.
            var owner = dialog.Owner;
            var anchor = owner?.Bounds ?? Screen.FromControl(dialog).WorkingArea;
            var area = Screen.FromRectangle(anchor).WorkingArea;
            dialog.MaximumSize = area.Size;
            dialog.Location = new Point(
                Math.Clamp(anchor.Left + (anchor.Width - dialog.Width) / 2, area.Left, area.Right - dialog.Width),
                Math.Clamp(anchor.Top + (anchor.Height - dialog.Height) / 2, area.Top, area.Bottom - dialog.Height));
        };
    }
}
