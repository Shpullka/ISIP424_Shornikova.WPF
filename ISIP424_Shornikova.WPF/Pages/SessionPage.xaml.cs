using ISIP424_Shornikova.WPF.Context;
using System;
using System.Collections.Generic;
using System.ComponentModel;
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
    public partial class SessionPage : Page
    {
        private Session _currentSession;
        private List<SeatViewModel> _seat = new List<SeatViewModel>();
        private bool _isHidingBooked = false;

        public SessionPage(Session session)
        {
            InitializeComponent();
            _currentSession = session;
            HeaderText.Text = _currentSession.Movie.Title + " | " + _currentSession.StartTime.ToString("dd.MM.yyyy HH:mm");
            LoadSeat();
        }

        private void LoadSeat()
        {
            var allSeat = Core.Context.Seat.Where(p => p.HallID == _currentSession.HallID).ToList();
            var bookedID = Core.Context.Ticket.Where(p => p.SessionID == _currentSession.SessionID).Select(p => p.SeatID).ToList();

            foreach (var seat in allSeat)
            {
                SeatViewModel selected = new SeatViewModel();
                selected.ID = seat.SeatID;
                selected.Row = seat.RowNumber;
                selected.Number = seat.SeatNumber;

                if (bookedID.Contains(seat.SeatID))
                {
                    selected.IsBooked = true;
                }
                else
                {
                    selected.IsBooked = false;
                }
                _seat.Add(selected);
            }
            SeatsItemsControl.ItemsSource = _seat;
        }

        private void HideBookedBtn_Click(object sender, RoutedEventArgs e)
        {
            _isHidingBooked = !_isHidingBooked;
            if (_isHidingBooked)
            {
                HideBookedBtn.Content = "Показать занятые";
            }
            else
            {
                HideBookedBtn.Content = "Скрыть занятые";
            }

            foreach (var seat in _seat)
            {
                if (seat.IsBooked)
                {
                    if (_isHidingBooked)
                    {
                        seat.SeatVisibility = Visibility.Hidden;
                    }
                    else
                    {
                        seat.SeatVisibility = Visibility.Visible;
                    }
                }
            }
            SeatsItemsControl.Items.Refresh();
        }

        private void Seat_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null)
            {
                SeatViewModel seat = btn.DataContext as SeatViewModel;
                if (seat != null && seat.IsBooked == false)
                {
                    seat.IsSelected = !seat.IsSelected;
                }
            }
        }

        private void ClearBtn_Click(object sender, RoutedEventArgs e)
        {
            foreach (var seat in _seat)
            {
                if (seat.IsBooked == false)
                {
                    seat.IsSelected = false;
                }
            }
        }

        private void CheckoutBtn_Click(object sender, RoutedEventArgs e)
        {
            List<int> selectedIDs = new List<int>();
            foreach (var seat in _seat)
            {
                if (seat.IsSelected == true)
                {
                    selectedIDs.Add(seat.ID);
                }
            }
            if (selectedIDs.Count == 0)
            {
                MessageBox.Show("Выберите хотя бы одно место!", "Внимание!", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                return;
            }
            NavigationService.Navigate(new CheckoutPage(_currentSession, selectedIDs));
        }

        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new MoviePage(_currentSession.Movie));
        }
    }
}
