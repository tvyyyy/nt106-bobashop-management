using BobaShop.ClientNetworkLogic.Theme;

namespace BobaShop.CustomerApp;

internal static class CustomerFonts
{
    public static readonly Font Hero = Create(40F, FontStyle.Bold);
    public static readonly Font Brand = Create(21F, FontStyle.Bold);
    public static readonly Font Title = Create(25F, FontStyle.Bold);
    public static readonly Font Heading = AppFonts.Heading;
    public static readonly Font BodyLarge = AppFonts.BodyLarge;
    public static readonly Font Body = AppFonts.Body;
    public static readonly Font BodyBold = AppFonts.BodyBold;
    public static readonly Font Caption = AppFonts.Caption;
    public static readonly Font Button = Create(14F, FontStyle.Bold);

    public static Font Create(float size, FontStyle style = FontStyle.Regular)
    {
        var family = AppFonts.Body.FontFamily;
        return family.IsStyleAvailable(style)
            ? new Font(family, size, style)
            : new Font(family, size, style & ~FontStyle.Italic);
    }
}
