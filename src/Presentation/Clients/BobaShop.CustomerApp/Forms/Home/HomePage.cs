using BobaShop.Application.Recommendations.Dtos;
using BobaShop.ClientNetworkLogic;
using BobaShop.ClientNetworkLogic.Controls;
using BobaShop.ClientNetworkLogic.Helpers;
using BobaShop.ClientNetworkLogic.Services;
using BobaShop.ClientNetworkLogic.Theme;
using BobaShop.CustomerApp.Controls;
using BobaShop.CustomerApp.Services;
using System.ComponentModel;
using System.IO;

namespace BobaShop.CustomerApp.Forms.Home;

[DesignerCategory("Code")]
public class HomePage : Panel
{
    private const int PagePadding = 32;
    private const int BannerHeight = 240;
    private const int SectionGap = 28;
    private const int PromotionGap = 20;
    private const int PromotionMinWidth = 300;

    private const int FeaturedLimit = 8;
    private const string BrandCupsResourceName = "brand_cups";

    private readonly IMenuService _menuService;
    private readonly IPromotionService _promotionService;
    private readonly List<PromotionCard> _promotionCards = new();

    private readonly RecommendationApiClient _apiClient;
    private readonly RecommendationPanel _pnlPopular;
    private readonly RecommendationPanel _pnlTopRated;
    private readonly RecommendationPanel _pnlNew;
    private readonly RecommendationPanel _pnlForYou;

    private readonly Label _lblPopular;
    private readonly Label _lblTopRated;
    private readonly Label _lblNew;
    private readonly Label _lblForYou;

    private readonly ImageSlideshow _banner;
    private readonly Label _lblPromotions;
    private readonly Label _lblPromotionStatus;
    private readonly Label _lblFeatured;
    private readonly LinkLabel _lnkViewAll;
    private readonly Label _lblFeaturedStatus;
    private readonly ProductGrid _grid;
    private readonly PageFooter _footer;

    private bool _isLayingOut;

    public HomePage(IMenuService menuService, IPromotionService promotionService)
    {
        _menuService = menuService;
        _promotionService = promotionService;
        _apiClient = new RecommendationApiClient("http://localhost:5227");

        AutoScroll = true;
        BackColor = AppColors.Background;

        _banner = new ImageSlideshow
        {
            BackColor = AppColors.BrandDark,
            ZoomAmount = 0.04F,
            ShowNavigation = true,
            TabStop = false,
        };
        _banner.SetImages(new[]
        {
            Properties.Resources.ResourceManager.GetObject(BrandCupsResourceName) as Image,
            Image.FromFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "download1.jpg")),
            Properties.Resources.Cach_pha_tra_sua_hoa_nhai_ngon_la_mieng,
        });

        _lblPromotions = CreateSectionTitle("Khuyến mãi");
        _lblPromotionStatus = CreateStatusLabel();
        _lblFeatured = CreateSectionTitle("Món nổi bật");
        _lblFeaturedStatus = CreateStatusLabel();

        _lblPopular = CreateSectionTitle("🔥 Bán chạy tuần này");
        _pnlPopular = new RecommendationPanel { BackColor = AppColors.Background };

        _lblTopRated = CreateSectionTitle("⭐ Đánh giá cao");
        _pnlTopRated = new RecommendationPanel { BackColor = AppColors.Background };

        _lblNew = CreateSectionTitle("✨ Món mới ra mắt");
        _pnlNew = new RecommendationPanel { BackColor = AppColors.Background };

        _lblForYou = CreateSectionTitle("💖 Dành cho bạn");
        _pnlForYou = new RecommendationPanel { BackColor = AppColors.Background };

        _pnlPopular.ProductClicked += (_, item) => ProductSelected?.Invoke(this, item.ProductID);
        _pnlTopRated.ProductClicked += (_, item) => ProductSelected?.Invoke(this, item.ProductID);
        _pnlNew.ProductClicked += (_, item) => ProductSelected?.Invoke(this, item.ProductID);
        _pnlForYou.ProductClicked += (_, item) => ProductSelected?.Invoke(this, item.ProductID);

        _lnkViewAll = new LinkLabel
        {
            AutoSize = true,
            Font = CustomerFonts.BodyBold,
            Text = "Xem tất cả thực đơn",
            LinkColor = AppColors.Primary,
            ActiveLinkColor = AppColors.PrimaryDark,
            VisitedLinkColor = AppColors.Primary,
            LinkBehavior = LinkBehavior.HoverUnderline,
            TabStop = true,
            UseMnemonic = false,
        };
        _lnkViewAll.LinkClicked += (_, _) => ViewAllRequested?.Invoke(this, EventArgs.Empty);

        _grid = new ProductGrid();
        _footer = new PageFooter();

        Controls.Add(_banner);
        Controls.Add(_lblPromotions);
        Controls.Add(_lblPromotionStatus);
        Controls.Add(_lblFeatured);
        Controls.Add(_lnkViewAll);
        Controls.Add(_lblFeaturedStatus);
        Controls.Add(_grid);

        Controls.Add(_lblPopular);
        Controls.Add(_pnlPopular);
        Controls.Add(_lblTopRated);
        Controls.Add(_pnlTopRated);
        Controls.Add(_lblNew);
        Controls.Add(_pnlNew);
        Controls.Add(_lblForYou);
        Controls.Add(_pnlForYou);

        Controls.Add(_footer);

        var btnRecommendBot = new Button
        {
            Text = "🤖",
            Size = new Size(52, 52),
            BackColor = AppColors.Primary,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI Emoji", 18f, FontStyle.Regular),
            Cursor = Cursors.Hand,
            Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
            Location = new Point(Math.Max(0, Width - 76), Math.Max(0, Height - 76)),
        };
        btnRecommendBot.FlatAppearance.BorderSize = 0;
        var path = new System.Drawing.Drawing2D.GraphicsPath();
        path.AddEllipse(0, 0, btnRecommendBot.Width, btnRecommendBot.Height);
        btnRecommendBot.Region = new Region(path);
        var tip = new ToolTip();
        tip.SetToolTip(btnRecommendBot, "Gợi ý dành riêng cho bạn");
        btnRecommendBot.Click += (_, _) => ScrollControlIntoView(_lblForYou);
        Controls.Add(btnRecommendBot);
        btnRecommendBot.BringToFront();

        Resize += (_, _) => LayoutContent();
        LayoutContent();
    }

    public event EventHandler? ViewAllRequested;
    public event EventHandler<int>? ProductSelected;

    public async Task LoadAsync()
    {
        SetStatus(_lblPromotionStatus, "Đang tải khuyến mãi...");
        SetStatus(_lblFeaturedStatus, "Đang tải món nổi bật...");

        var promotionsTask = LoadPromotionsAsync();
        var featuredTask = LoadFeaturedAsync();
        await promotionsTask;
        await featuredTask;

        var (currentUserId, accessToken) = ResolveCurrentUserSession();
        _apiClient.SetAccessToken(accessToken);

        bool isLoggedIn = currentUserId > 0;
        _lblForYou.Visible = isLoggedIn;
        _pnlForYou.Visible = isLoggedIn;
        LayoutContent();

        List<RecommendedProductDto> popularData, topRatedData, newData;
        var forYouData = new List<RecommendedProductDto>();

        try
        {
            popularData = await _apiClient.GetPopularAsync();
            topRatedData = await _apiClient.GetTopRatedAsync();
            newData = await _apiClient.GetNewArrivalsAsync();
            if (isLoggedIn)
            {
                forYouData = await _apiClient.GetForUserAsync(currentUserId);
            }
        }
        catch
        {
            // Fallback sang dữ liệu mẫu khi WebAPI chưa mở endpoint /api/recommendations
            popularData = await _apiClient.GetPopularMockAsync();
            topRatedData = await _apiClient.GetTopRatedMockAsync();
            newData = await _apiClient.GetNewArrivalsMockAsync();
            if (isLoggedIn)
            {
                forYouData = await _apiClient.GetForYouMockAsync(currentUserId);
            }
        }

        if (!IsDisposed)
        {
            _pnlPopular.LoadData(popularData, _apiClient);
            _pnlTopRated.LoadData(topRatedData, _apiClient);
            _pnlNew.LoadData(newData, _apiClient);
            if (isLoggedIn)
            {
                _pnlForYou.LoadData(forYouData, _apiClient);
            }
        }
    }

    private static (int UserId, string? Token) ResolveCurrentUserSession()
    {
        var current = SessionManager.Current;
        if (current is null) return (0, null);

        var type = current.GetType();
        var token = type.GetProperty("Token")?.GetValue(current) as string
                 ?? type.GetProperty("AccessToken")?.GetValue(current) as string;

        int userId = 0;
        var userObj = type.GetProperty("User")?.GetValue(current) ?? current;
        var idVal = userObj.GetType().GetProperty("UserId")?.GetValue(userObj)
                 ?? userObj.GetType().GetProperty("UserID")?.GetValue(userObj)
                 ?? userObj.GetType().GetProperty("Id")?.GetValue(userObj);
        if (idVal is int id) userId = id;

        return (userId, token);
    }

    private static Label CreateSectionTitle(string text)
    {
        return new Label
        {
            AutoSize = true,
            Font = CustomerFonts.Title,
            ForeColor = AppColors.TextPrimary,
            Text = text,
            UseMnemonic = false,
        };
    }

    private static Label CreateStatusLabel()
    {
        return new Label
        {
            AutoSize = true,
            Font = CustomerFonts.Body,
            ForeColor = AppColors.TextSecondary,
            UseMnemonic = false,
            Visible = false,
        };
    }

    private async Task LoadPromotionsAsync()
    {
        try
        {
            var promotions = await _promotionService.GetActivePromotionsAsync();
            if (IsDisposed) return;

            foreach (var card in _promotionCards)
            {
                Controls.Remove(card);
                card.Dispose();
            }

            _promotionCards.Clear();
            foreach (var promotion in promotions)
            {
                var card = new PromotionCard(promotion);
                _promotionCards.Add(card);
                Controls.Add(card);
            }

            SetStatus(_lblPromotionStatus, promotions.Count == 0 ? "Hiện chưa có khuyến mãi nào." : null);
        }
        catch (Exception)
        {
            if (!IsDisposed)
            {
                SetStatus(_lblPromotionStatus, "Không tải được khuyến mãi.");
            }
        }
    }

    private async Task LoadFeaturedAsync()
    {
        try
        {
            var products = await _menuService.GetFeaturedProductsAsync();
            if (IsDisposed) return;

            _grid.SetProducts(products.Take(FeaturedLimit));
            SetStatus(_lblFeaturedStatus, products.Count == 0 ? "Hiện chưa có món nổi bật." : null);
        }
        catch (Exception)
        {
            if (!IsDisposed)
            {
                SetStatus(_lblFeaturedStatus, "Không tải được món nổi bật.");
            }
        }
    }

    private void SetStatus(Label label, string? text)
    {
        label.Text = text ?? string.Empty;
        label.Visible = text is not null;
        LayoutContent();
    }

    private void LayoutContent()
    {
        if (_isLayingOut) return;

        _isLayingOut = true;
        try
        {
            var padding = UiScale.Px(PagePadding);
            var width = Math.Max(UiScale.Px(400), ClientSize.Width - (padding * 2));

            var origin = AutoScrollPosition;
            var x = padding + origin.X;
            var y = padding + origin.Y;
            var titleInset = UiScale.Px(6);

            _banner.SetBounds(x, y, width, UiScale.Px(BannerHeight));
            y += UiScale.Px(BannerHeight) + UiScale.Px(SectionGap);

            // Khuyến mãi.
            _lblPromotions.Location = new Point(x - titleInset, y);
            y += _lblPromotions.PreferredHeight + UiScale.Px(8);

            _lblPromotionStatus.Location = new Point(x, y);
            if (_lblPromotionStatus.Visible)
            {
                y += _lblPromotionStatus.PreferredHeight + UiScale.Px(12);
            }

            if (_promotionCards.Count > 0)
            {
                var gap = UiScale.Px(PromotionGap);
                var fitting = Math.Max(1, (width + gap) / (UiScale.Px(PromotionMinWidth) + gap));
                var columns = Math.Min(_promotionCards.Count, fitting);
                var cardWidth = ((width + gap) / columns) - gap;
                var cardHeight = UiScale.Px(PromotionCard.CardHeight);
                for (var i = 0; i < _promotionCards.Count; i++)
                {
                    var column = i % columns;
                    var row = i / columns;
                    _promotionCards[i].SetBounds(
                        x + (column * (cardWidth + gap)),
                        y + (row * (cardHeight + gap)),
                        cardWidth,
                        cardHeight);
                }

                var rows = (_promotionCards.Count + columns - 1) / columns;
                y += (rows * (cardHeight + gap)) - gap;
            }

            y += UiScale.Px(SectionGap);

            // Món nổi bật.
            _lblFeatured.Location = new Point(x - titleInset, y);
            _lnkViewAll.Location = new Point(
                x + width - _lnkViewAll.PreferredWidth,
                y + _lblFeatured.PreferredHeight - _lnkViewAll.PreferredHeight - UiScale.Px(8));
            y += _lblFeatured.PreferredHeight + UiScale.Px(8);

            _lblFeaturedStatus.Location = new Point(x, y);
            if (_lblFeaturedStatus.Visible)
            {
                y += _lblFeaturedStatus.PreferredHeight + UiScale.Px(12);
            }

            _grid.Location = new Point(x - _grid.HorizontalInset, y);
            y += _grid.LayoutForWidth(width) + UiScale.Px(SectionGap);

            // --- 4 KHỐI GỢI Ý ---
            int panelHeight = UiScale.Px(280);

            // Bán chạy
            _lblPopular.Location = new Point(x - titleInset, y);
            y += _lblPopular.PreferredHeight + UiScale.Px(8);
            _pnlPopular.SetBounds(x, y, width, panelHeight);
            y += panelHeight + UiScale.Px(SectionGap);

            // Đánh giá cao
            _lblTopRated.Location = new Point(x - titleInset, y);
            y += _lblTopRated.PreferredHeight + UiScale.Px(8);
            _pnlTopRated.SetBounds(x, y, width, panelHeight);
            y += panelHeight + UiScale.Px(SectionGap);

            // Món mới
            _lblNew.Location = new Point(x - titleInset, y);
            y += _lblNew.PreferredHeight + UiScale.Px(8);
            _pnlNew.SetBounds(x, y, width, panelHeight);
            y += panelHeight + UiScale.Px(SectionGap);

            // Dành cho bạn (chỉ tính chiều cao khi đã đăng nhập)
            if (_pnlForYou.Visible)
            {
                _lblForYou.Location = new Point(x - titleInset, y);
                y += _lblForYou.PreferredHeight + UiScale.Px(8);
                _pnlForYou.SetBounds(x, y, width, panelHeight);
                y += panelHeight + UiScale.Px(SectionGap);
            }

            // Chân trang
            _footer.SetBounds(origin.X, y, ClientSize.Width, UiScale.Px(PageFooter.FooterHeight));
        }
        finally
        {
            _isLayingOut = false;
        }
    }
}