using BobaShop.ClientNetworkLogic.Helpers;

namespace BobaShop.CustomerApp.Services;

internal static class ProductImages
{
    private static readonly IReadOnlyDictionary<string, Lazy<Image?>> Photos =
        new Dictionary<string, Lazy<Image?>>(StringComparer.Ordinal)
        {
            ["bac xiu"] = Photo("bac-xiu.jpg"),
            ["ca phe sua da"] = Photo("ca-phe-sua-da.png"),
            ["cappuccino"] = Photo("cappuccino.png"),
            ["ca phe da xay"] = Photo("ca-phe-da-xay.jpg"),
            ["ca phe den da"] = Photo("ca-phe-den-da.jpg"),
            ["ca phe muoi"] = Photo("ca-phe-muoi.jpeg"),
            ["cold brew cam"] = Photo("cold-brew-cam.png"),
            ["cookie & cream da xay"] = Photo("cookie-cream.jpg"),
            ["americano sua"] = Photo("americano-sua.jpg"),
            ["latte"] = Photo("latte.jpg"),
            ["americano"] = Photo("americano.jpg"),
            ["cortado"] = Photo("cortado.jpg"),
            ["espresso"] = Photo("espresso.jpg"),
            ["chocolate nong"] = Photo("chocolate-nong.jpg"),
            ["ca cao"] = Photo("ca-cao.jpg"),
        };

    // Ảnh dùng chung giữa thẻ, chi tiết và giỏ hàng trong suốt vòng đời ứng dụng.
    public static Image? Find(string productName) =>
        Photos.TryGetValue(SearchText.Normalize(productName), out var photo) ? photo.Value : null;

    private static Lazy<Image?> Photo(string fileName) => new(() =>
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Resources", "Products", fileName);
        if (!File.Exists(path))
        {
            return null;
        }

        using var original = Image.FromFile(path);
        return new Bitmap(original);
    });
}
