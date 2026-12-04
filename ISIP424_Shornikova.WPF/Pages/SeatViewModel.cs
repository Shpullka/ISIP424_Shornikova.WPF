using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace ISIP424_Shornikova.WPF.Pages
{
    internal class SeatViewModel : INotifyPropertyChanged
    {
        private bool _isSelected;
        private Visibility _seatVisibility = Visibility.Visible;
        public int ID { get; set; }
        public int Row { get; set; }
        public int Number { get; set; }
        public bool IsBooked { get; set; }

        public bool IsSelected
        {
            get { return _isSelected; }
            set
            {
                _isSelected = value;
                OnPropertyChanged("IsSelected");
            }
        }

        public Visibility SeatVisibility
        {
            get { return _seatVisibility; }
            set
            {
                _seatVisibility = value;
                OnPropertyChanged("SeatVisibility");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(name));
            }
        }
    }
}
