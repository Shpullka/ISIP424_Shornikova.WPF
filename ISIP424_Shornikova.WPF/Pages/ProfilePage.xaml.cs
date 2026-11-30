using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Data.Entity;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ISIP424_Shornikova.WPF.Pages
{
    public partial class ProfilePage : Page
    {
        public ProfilePage()
        {
            InitializeComponent();
            LoadUserData();
        }

        private void LoadUserData()
        {
            UserInfo.Text = "Пользователь: " + Core.CurrentUser.Login;
            var tickets = Core.Context.Ticket.Include(p => p.Session.Movie).Include(p => p.Session.Hall).Include(p => p.Seat).Where(p => p.UserID == Core.CurrentUser.UserID).ToList();
            TicketsList.ItemsSource = tickets;
        }

        private void LogoutBtn_Click(object sender, RoutedEventArgs e)
        {
            Core.Logout();
            NavigationService.Navigate(new MainPage());
        }

        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new MainPage());
        }
    }
}