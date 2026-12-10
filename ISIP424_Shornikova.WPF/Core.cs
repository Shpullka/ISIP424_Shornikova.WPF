using ISIP424_Shornikova.WPF.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISIP424_Shornikova.WPF
{
    public class Core
    {
        public static OnlineStoreBDEntities Context = new OnlineStoreBDEntities();
        public class CartItem
        {
            public Products Product { get; set; }
            public int Quantity { get; set; }
            public decimal Total
            {
                get { return Product.Price* Quantity; }
                set { }
            }
        }

        public static class Cart
        {
            public static List<CartItem> Items = new List<CartItem>();
            public static void AddProduct(Products product)
            {
                var existing = Items.FirstOrDefault(p => p.Product.Id == product.Id);
                if (existing != null)
                {
                    existing.Quantity++;
                }
                else
                {
                    Items.Add(new CartItem
                    {
                        Product = product,
                        Quantity = 1
                    });
                }
            }

            public static decimal GetTotalPrice()
            {
                return Items.Sum(p => p.Total);
            }
        }
    }
}
