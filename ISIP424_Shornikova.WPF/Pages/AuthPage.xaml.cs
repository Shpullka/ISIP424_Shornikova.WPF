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
    public partial class AuthPage : Page
    {
        public AuthPage()
        {
            InitializeComponent();
        }

        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text;
            string pass = PasswordBox.Password;

            User user = Core.Context.User.FirstOrDefault(p => p.Login == login && p.Password == pass);
            if (user != null)
            {
                Core.CurrentUser = user;
                Core.IsAuthorized = true;
                MessageBox.Show("Успешный вход!", "Поздравляем", MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService.Navigate(new MainPage());
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль!", "Внимание!", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void RegisterBtn_Click(object sender, RoutedEventArgs e)
        {
            if (LoginBox.Text == "" || PasswordBox.Password == "")
            {
                MessageBox.Show("Заполните все поля!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            User newUser = new User();
            newUser.Login = LoginBox.Text;
            newUser.Password = PasswordBox.Password;
            Core.Context.User.Add(newUser);
            Core.Context.SaveChanges();
            MessageBox.Show("Аккаунт создан! Теперь нажмите 'Войти'", "Поздравляем!", MessageBoxButton.OK, MessageBoxImage.Asterisk);
        }

        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new MainPage());
        }
    }
}
