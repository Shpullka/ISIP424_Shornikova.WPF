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
        private Session _session;
        private List<int> _selectedSeat;
        private decimal _totalPrice;

        public CheckoutPage(Session session, List<int> selectedSeat)
        {
            InitializeComponent();
            _session = session;
            _selectedSeat = selectedSeat;
            _totalPrice = _session.Price * _selectedSeat.Count;

            MovieInfo.Text = "Фильм: " + _session.Movie.Title;
            TimeInfo.Text = "Зал: " + _session.Hall.Name + " | " + _session.StartTime.ToString("dd.MM.yyyy HH:mm");
            SeatInfo.Text = "Количество мест: " + _selectedSeat.Count;
            PriceInfo.Text = "Итого: " + _totalPrice.ToString() + "руб.";
        }

        private void ConfirmBtn_Click(object sender,  RoutedEventArgs e)
        {
            foreach (var seat in _selectedSeat)
            {
                Ticket ticket = new Ticket();
                ticket.UserID = Core.CurrentUser.UserID;
                ticket.SessionID = _session.SessionID;
                ticket.SeatID = seat;
                Core.Context.Ticket.Add(ticket);
            }
            Core.Context.SaveChanges();
            MessageBox.Show("Билеты успешно куплены!", "Поздравляем!", MessageBoxButton.OK, MessageBoxImage.Asterisk);
            NavigationService.Navigate(new MainPage());
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new SessionPage(_session));
        }

    }
}
