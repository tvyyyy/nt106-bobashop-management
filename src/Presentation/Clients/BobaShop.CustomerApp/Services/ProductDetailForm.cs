using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using BobaShop.ClientNetworkLogic.Helpers;
using BobaShop.CustomerApp.Services;

namespace BobaShop.CustomerApp.Forms
{
    public partial class picProduct : Form
    {
        private readonly MenuProduct? _product;
        private int _quantity = 1;

        // Constructor mặc định cho Visual Studio Designer
        public picProduct()
        {
            InitializeComponent();
        }

        // Constructor nhận dữ liệu món và ảnh tương ứng khi khách bấm vào thẻ món
        public picProduct(MenuProduct product, Image? image) : this()
        {
            _product = product ?? throw new ArgumentNullException(nameof(product));

            Text = $"Chi tiết món - {_product.ProductName}";
            lblProductName.Text = _product.ProductName;
            lblBasePrice.Text = Formatter.Currency(_product.Price);

            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.Image = image ?? Properties.Resources.Cach_pha_tra_sua_hoa_nhai_ngon_la_mieng;

            // Gắn giá phụ thu lên nhãn để khách dễ thấy
            rbSizeS.Text = "S (+0đ)";
            rbSizeM.Text = "M (+5.000đ)";
            rbSizeL.Text = "L (+10.000đ)";

            chkTranChauDen.Text = "Trân châu đen (+5k)";
            chkTranChauTrang.Text = "Trân châu trắng (+6k)";
            chkThachDua.Text = "Thạch dừa (+5k)";
            chkPudding.Text = "Pudding (+7k)";
            chkKemCheese.Text = "Kem Cheese (+10k)";

            // Gắn sự kiện thay đổi tùy chọn để cập nhật tổng tiền trên nút Thêm vào giỏ
            rbSizeS.CheckedChanged += Option_CheckedChanged;
            rbSizeM.CheckedChanged += Option_CheckedChanged;
            rbSizeL.CheckedChanged += Option_CheckedChanged;

            chkTranChauDen.CheckedChanged += Option_CheckedChanged;
            chkTranChauTrang.CheckedChanged += Option_CheckedChanged;
            chkThachDua.CheckedChanged += Option_CheckedChanged;
            chkPudding.CheckedChanged += Option_CheckedChanged;
            chkKemCheese.CheckedChanged += Option_CheckedChanged;

            btnMinus.Click += BtnMinus_Click;
            btnPlus.Click += BtnPlus_Click;
            btnAddToCart.Click += BtnAddToCart_Click;

            UpdateTotalDisplay();
        }

        private void picProduct_Load(object sender, EventArgs e)
        {
            // Bỏ chọn mặc định ở nhóm Topping (vì RadioButton trong GroupBox tự tick cái đầu tiên)
            if (_product is not null)
            {
                chkTranChauDen.Checked = false;
                chkTranChauTrang.Checked = false;
                chkThachDua.Checked = false;
                chkPudding.Checked = false;
                chkKemCheese.Checked = false;
                UpdateTotalDisplay();
            }
        }

        private void Option_CheckedChanged(object? sender, EventArgs e)
        {
            UpdateTotalDisplay();
        }

        private void BtnMinus_Click(object? sender, EventArgs e)
        {
            if (_quantity > 1)
            {
                _quantity--;
                lblQuantity.Text = _quantity.ToString();
                UpdateTotalDisplay();
            }
        }

        private void BtnPlus_Click(object? sender, EventArgs e)
        {
            _quantity++;
            lblQuantity.Text = _quantity.ToString();
            UpdateTotalDisplay();
        }

        private decimal GetSizeExtraPrice()
        {
            if (rbSizeL.Checked) return 10000m;
            if (rbSizeM.Checked) return 5000m;
            return 0m;
        }

        private List<CartTopping> GetSelectedToppings()
        {
            var toppings = new List<CartTopping>();
            if (chkTranChauDen.Checked) toppings.Add(new CartTopping { ToppingName = "Trân châu đen", Price = 5000m });
            if (chkTranChauTrang.Checked) toppings.Add(new CartTopping { ToppingName = "Trân châu trắng", Price = 6000m });
            if (chkThachDua.Checked) toppings.Add(new CartTopping { ToppingName = "Thạch dừa", Price = 5000m });
            if (chkPudding.Checked) toppings.Add(new CartTopping { ToppingName = "Pudding", Price = 7000m });
            if (chkKemCheese.Checked) toppings.Add(new CartTopping { ToppingName = "Kem Cheese", Price = 10000m });
            return toppings;
        }

        private void UpdateTotalDisplay()
        {
            if (_product is null) return;

            decimal toppingTotal = 0m;
            foreach (var t in GetSelectedToppings())
            {
                toppingTotal += t.Price;
            }

            decimal unitPrice = _product.Price + GetSizeExtraPrice() + toppingTotal;
            decimal total = unitPrice * _quantity;

            lblBasePrice.Text = Formatter.Currency(unitPrice);
            btnAddToCart.Text = $"\U0001f6d2  Thêm vào giỏ ({Formatter.Currency(total)})";
        }

        private void BtnAddToCart_Click(object? sender, EventArgs e)
        {
            if (_product is null) return;

            string size = rbSizeL.Checked ? "L" : rbSizeM.Checked ? "M" : "S";

            string sugar = rbSugar100.Checked ? "100%"
                         : rbSugar70.Checked ? "70%"
                         : rbSugar50.Checked ? "50%"
                         : "0%";

            string ice = rbIce100.Checked ? "100%"
                       : rbIce70.Checked ? "70%"
                       : rbIce50.Checked ? "50%"
                       : "0%";

            var item = new CartItem
            {
                ProductID = _product.ProductId,
                ProductName = _product.ProductName,
                ProductImage = pictureBox1.Image,
                BasePrice = _product.Price + GetSizeExtraPrice(),
                Quantity = _quantity,
                Size = size,
                SugarLevel = sugar,
                IceLevel = ice,
                Note = textBox1.Text.Trim(),
                Toppings = GetSelectedToppings(),
                IsSelected = true
            };

            CartService.Current.AddItem(item);
            DialogResult = DialogResult.OK;
            Close();
        }

        private void txtNote_TextChanged(object sender, EventArgs e) { }
        private void roundedTextBox1_TextChanged(object sender, EventArgs e) { }
    }
}