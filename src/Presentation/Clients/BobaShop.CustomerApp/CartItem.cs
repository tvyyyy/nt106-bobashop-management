using System;
using System.Collections.Generic;
using System.Drawing;
using BobaShop.Domain.Enums;

namespace BobaShop.CustomerApp
{
    public class CartTopping
    {
        public int ToppingID { get; set; }
        public string ToppingName { get; set; } = "";
        public decimal Price { get; set; }
    }

    public class CartItem
    {
        public Image? ProductImage { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; } = "Trà Sữa";
        public decimal BasePrice { get; set; }
        public int Quantity { get; set; } = 1;
        public string Size { get; set; } = "M";
        public string SugarLevel { get; set; } = "100%";
        public string IceLevel { get; set; } = "100%";
        public string Note { get; set; } = "";
        public bool IsSelected { get; set; } = true;

        public List<CartTopping> Toppings { get; set; } = new List<CartTopping>();

        public decimal UnitPrice
        {
            get
            {
                decimal toppingTotal = 0;
                if (Toppings != null)
                {
                    foreach (var t in Toppings)
                    {
                        toppingTotal += t.Price;
                    }
                }
                return BasePrice + toppingTotal;
            }
        }

        public decimal TotalPrice => UnitPrice * Quantity;

        public DrinkSize ToDrinkSize() => Size.Trim().ToUpperInvariant() switch
        {
            "S" => DrinkSize.S,
            "L" => DrinkSize.L,
            _ => DrinkSize.M
        };

        public SugarLevel ToSugarLevel() => SugarLevel.Trim().Replace("%", "") switch
        {
            "0" => Domain.Enums.SugarLevel.Percent0,
            "30" => Domain.Enums.SugarLevel.Percent30,
            "50" => Domain.Enums.SugarLevel.Percent50,
            "70" => Domain.Enums.SugarLevel.Percent70,
            _ => Domain.Enums.SugarLevel.Percent100
        };

        public IceLevel ToIceLevel() => IceLevel.Trim().Replace("%", "").ToLowerInvariant() switch
        {
            "0" or "noice" or "không đá" => Domain.Enums.IceLevel.NoIce,
            "30" or "50" or "70" or "less" or "ít đá" => Domain.Enums.IceLevel.Less,
            "extra" or "nhiều đá" => Domain.Enums.IceLevel.Extra,
            _ => Domain.Enums.IceLevel.Normal
        };
    }
}
