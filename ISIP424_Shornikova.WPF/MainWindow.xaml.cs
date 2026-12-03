using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using ISIP424_Shornikova.WPF.Pages;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ISIP424_Shornikova.WPF
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new BuilderPage());
        }

        private void BtnBuilder_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new BuilderPage());
        }

        private void BtnSaved_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new SavedBuildsPage());
        }
    }
}
