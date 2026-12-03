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
    public partial class BuilderPage : Page
    {
        public BuilderPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            Core.AllPaths = Core.Context.basepart_.Include(p => p.manufacturer_).Include(p => p.parttype_).ToList();
            CmbManufacturer.Items.Add("Все производители");
            var manufacturers = Core.Context.manufacturer_.ToList();
            foreach (var m in manufacturers)
            {
                CmbManufacturer.Items.Add(m.name);
            }
            CmbManufacturer.SelectedIndex = 0;

            CmbPartType.Items.Add("Все типы");
            var types = Core.Context.parttype_.ToList();
            foreach (var t in types)
            {
                CmbPartType.Items.Add(t.name);
            }
            CmbPartType.SelectedIndex = 0;

            RefreshPartsList();
            RefreshSelectedList();
        }

        private void RefreshPartsList()
        {
            var filtered = Core.AllPaths.ToList();
            if (!string.IsNullOrWhiteSpace(TxtSearch.Text))
            {
                string search = TxtSearch.Text.ToLower();
                filtered = filtered.Where(p => p.name.ToLower().Contains(search)).ToList();
            }

            if (CmbManufacturer.SelectedIndex > 0)
            {
                string manufacturer = CmbManufacturer.SelectedItem.ToString();
                filtered = filtered.Where(p => p.manufacturer_.name == manufacturer).ToList();
            }

            if (CmbPartType.SelectedIndex > 0)
            {
                string type = CmbPartType.SelectedItem.ToString();
                filtered = filtered.Where(p => p.parttype_.name == type).ToList();
            }
            LstParts.ItemsSource = filtered;
        }

        private void RefreshSelectedList()
        {
            LstSelected.ItemsSource = null;
            LstSelected.ItemsSource = Core.SelectedParts;

            decimal total = 0;
            foreach (var part in Core.SelectedParts)
            {
                total += part.price;
            }
            TxtTotalPrice.Text = total.ToString();
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            RefreshPartsList();
        }

        private void CmbManufacturer_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CmbManufacturer.SelectedItem != null)
            {
                RefreshPartsList();
            }
        }

        private void CmbPartType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CmbPartType.SelectedItem != null)
            {
                RefreshPartsList();
            }
        }

        private void BtnAddPart_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
