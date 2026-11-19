using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using BobaShop.Application.Recommendations.Dtos;
using BobaShop.ClientNetworkLogic.Services;
using BobaShop.ClientNetworkLogic.Theme;

namespace BobaShop.CustomerApp.Controls
{
    public class RecommendationPanel : UserControl
    {
        private FlowLayoutPanel flpCards;

        public RecommendationPanel()
        {
            this.Size = new Size(800, 280);
            this.BackColor = AppColors.Background;

            flpCards = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                WrapContents = false,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(10)
            };
            this.Controls.Add(flpCards);
        }

        public void LoadData(List<RecommendedProductDto> data, RecommendationApiClient apiClient)
        {
            flpCards.Controls.Clear();

            if (data == null || data.Count == 0)
            {
                Label lblEmpty = new Label
                {
                    Text = "Chưa có gợi ý nào",
                    Font = new Font("Segoe UI", 10, FontStyle.Italic),
                    ForeColor = AppColors.TextSecondary,
                    Margin = new Padding(20)
                };
                flpCards.Controls.Add(lblEmpty);
                return;
            }

            foreach (var item in data)
            {
                ProductMiniCard card = new ProductMiniCard();
                Image? img = apiClient.LoadImage(item.ImageURL);
                card.SetData(item.Name, item.Price, item.Reason, img);
                card.Click += (s, e) => MessageBox.Show($"Bạn vừa chọn món: {item.Name}", "Thông báo");
                flpCards.Controls.Add(card);
            }
        }
    }
}