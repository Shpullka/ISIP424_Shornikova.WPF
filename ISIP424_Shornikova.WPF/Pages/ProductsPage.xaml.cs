using ISIP424_Shornikova.WPF.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ISIP424_Shornikova.WPF.Pages
{
    public partial class ProductsPage : Page
    {
        public ProductsPage()
        {
            InitializeComponent();
            ProductsItemsControl.ItemsSource = Core.Context.Products.ToList();
        }

        private void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null)
            {
                Products selectedProduct = btn.DataContext as Products;
                if (selectedProduct != null)
                {
                    Core.Cart.AddProduct(selectedProduct);
                    MessageBox.Show($"Товар «{selectedProduct.Name}» добавлен в корзину!", "Корзина", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }
    }
}
