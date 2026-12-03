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
using ISIP424_Shornikova.WPF.Context;

namespace ISIP424_Shornikova.WPF.Pages
{
    public partial class SavedBuildsPage : Page
    {
        public SavedBuildsPage()
        {
            InitializeComponent();
            LoadSavedBuilds();
        }

        private void LoadSavedBuilds()
        {
            var assemblies = Core.Context.assembly_.Include(p => p.partassembly_).ToList();
            LstSavedBuilds.ItemsSource = assemblies;
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadSavedBuilds();
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new BuilderPage());
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            assembly_ selected = LstSavedBuilds.SelectedItem as assembly_;
            if (selected == null)
            {
                MessageBox.Show("Выберите сборку для удаления", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            MessageBoxResult result = MessageBox.Show("Удалить сборку \"" + selected.name + "\"?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes)
            {
                return;
            }
            var links = Core.Context.partassembly_.Where(p => p.assemblyid == selected.id).ToList();
            foreach (var link in links )
            {
                Core.Context.partassembly_.Remove(link);
            }
            Core.Context.assembly_.Remove(selected);
            Core.Context.SaveChanges();
            MessageBox.Show("Сборка удалена", "Поздравляем", MessageBoxButton.OK, MessageBoxImage.Exclamation);
            LoadSavedBuilds();
        }
    }
}
