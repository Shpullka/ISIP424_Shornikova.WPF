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
    public partial class CheckoutPage : Page
    {
        public CheckoutPage()
        {
            InitializeComponent();
            OrderSummaryList.ItemsSource = Core.Cart.Items.ToList();
            TxtTotalPrice.Text = $"Общая цена: {Core.Cart.GetTotalPrice():N2} ₽";
        }

        private void PlaceOrder_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtFullName.Text) || string.IsNullOrWhiteSpace(TxtEmail.Text) || string.IsNullOrWhiteSpace(TxtAddress.Text))
            {
                MessageBox.Show("Заполните все поля!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            Orders newOrder = new Orders
            {
                FullName = TxtFullName.Text.Trim(),
                Email = TxtEmail.Text.Trim(),
                Address = TxtAddress.Text.Trim(),
                TotalPrice = Core.Cart.GetTotalPrice(),
                OrderDate = DateTime.Now
            };
            Core.Context.Orders.Add(newOrder);
            Core.Context.SaveChanges();

            foreach (var item in Core.Cart.Items)
            {
                OrderItems orderItem = new OrderItems
                {
                    OrderId = newOrder.Id,
                    ProductId = item.Product.Id,
                    Quantity = item.Quantity,
                    Price = item.Product.Price
                };
                Core.Context.OrderItems.Add(orderItem);
            }
            Core.Context.SaveChanges();
            MessageBox.Show("Заказ успешно оформлен и сохранен в БД!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            NavigationService.Navigate(new ProductsPage());
        }
    }
}

