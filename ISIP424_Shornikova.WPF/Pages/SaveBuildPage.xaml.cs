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
    public partial class SaveBuildPage : Page
    {
        public SaveBuildPage()
        {
            InitializeComponent();
            LstSelected.ItemsSource = Core.SelectedParts;
            if (Core.SelectedParts.Count == 0)
            {
                MessageBox.Show("Сборка пуста. Нечего сохранять", "Внимание", MessageBoxButton.OK, MessageBoxImage.Stop);
                NavigationService.Navigate(new BuilderPage());
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            string buildName = TxtBuildName.Text;
            string author = TxtAuthorName.Text;
            if (string.IsNullOrWhiteSpace(buildName) || string.IsNullOrWhiteSpace(author))
            {
                MessageBox.Show("Введите название сборки и имя автора", "Внимание", MessageBoxButton.OK, MessageBoxImage.Stop);
                return;
            }

            assembly_ newAssembly = new assembly_();
            newAssembly.name = buildName;
            newAssembly.author = author;
            Core.Context.assembly_.Add(newAssembly);
            Core.Context.SaveChanges();

            foreach (var part in Core.SelectedParts)
            {
                partassembly_ p = new partassembly_();
                p.assemblyid = newAssembly.id;
                p.partid = part.id;
                Core.Context.partassembly_.Add(p);
            }
            Core.Context.SaveChanges();
            MessageBox.Show("Сборка сохранена!", "Поздравляем", MessageBoxButton.OK, MessageBoxImage.Asterisk);
            Core.SelectedParts.Clear();
            NavigationService.Navigate(new SavedBuildsPage());
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new BuilderPage());
        }
    }
}
