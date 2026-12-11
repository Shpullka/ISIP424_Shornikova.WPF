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
            //manufacturers.Insert(0,"");
            //CmbManufacturer.ite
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

            var displayList = new List<object>();
            foreach (var part in filtered)
            {
                string specs = "";
                if (part.parttype_.name == "CPU" && part.cpu_ != null)
                {
                    specs = "Сокет: " + part.cpu_.socket_.name + ", Ядер: " + part.cpu_.numberofcores;
                }
                else if (part.parttype_.name == "GPU" && part.gpu_ != null)
                {
                    specs = "Память: " + part.gpu_.videomemory + " ГБ";
                }
                else if (part.parttype_.name == "Motherboard" && part.motherboard_ != null)
                {
                    specs = "Сокет: " + part.motherboard_.socket_.name;
                }
                else if (part.parttype_.name == "RAM" && part.ram_ != null)
                {
                    specs = part.ram_.memorytype_.name + ", " + part.ram_.capacity + " ГБ";
                }
                displayList.Add(new
                {
                    name = part.name,
                    manufacturer_name = part.manufacturer_.name,
                    price = part.price,
                    image = part.image,
                    specs_text = specs,
                    original = part
                });
            }
            LstParts.ItemsSource = displayList;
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
            TxtTotalPrice.Text = total.ToString("N0") + " ₽";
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
            Button btn = sender as Button;
            if (btn == null)
            {
                return;
            }

            basepart_ part = btn.Tag as basepart_;
            if (part == null)
            {
                return;
            }

            if (!CheckCompatibility(part))
            {
                return;
            }

            string typeName = part.parttype_.name;
            bool replace = false;
            if (typeName == "CPU" || typeName == "Motherboard" || typeName == "GPU" || typeName == "Case" || typeName == "PowerSupply" || typeName == "ProcessorCooler")
            {
                replace = true;
            }

            if (replace)
            {
                basepart_ existing = null;
                foreach (var p in Core.SelectedParts)
                {
                    if (p.parttypeid == part.parttypeid)
                    {
                        existing = p;
                        break;
                    }
                }
                if (existing != null)
                {
                    Core.SelectedParts.Remove(existing);
                }
            }
            Core.SelectedParts.Add(part);
            RefreshSelectedList();
        }

        private void BtnRemove_Click(object sender, RoutedEventArgs e)
        {
            basepart_ part = LstSelected.SelectedItem as basepart_;
            if (part == null)
            {
                return;
            }
            Core.SelectedParts.Remove(part);
            RefreshSelectedList();
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            Core.SelectedParts.Clear();
            RefreshSelectedList();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (Core.SelectedParts.Count == 0)
            {
                MessageBox.Show("Сборка пуста", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            NavigationService.Navigate(new SaveBuildPage());
        }

        private bool CheckCompatibility(basepart_ newPart)
        {
            string typeName = newPart.parttype_.name;
            if (typeName == "CPU")
            {
                basepart_ mb = null;
                basepart_ cooler = null;
                foreach (var p in Core.SelectedParts)
                {
                    if (p.parttype_.name == "Motherboard") mb = p;
                    if (p.parttype_.name == "ProcessorCooler") cooler = p;
                }

                if (mb != null && mb.motherboard_.socketid != newPart.cpu_.socketid)
                {
                    MessageBox.Show("Несовместимый сокет CPU и материнской платы!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }
                if (cooler != null)
                {
                    bool ok = Core.Context.socketprocessorcooler_.Any(p => p.processorcoolerid == cooler.id && p.socketid == newPart.cpu_.socketid);
                    if (!ok)
                    {
                        MessageBox.Show("Кулер не поддерживает сокет CPU!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return false;
                    }
                }
            }

            if (typeName == "Motherboard")
            {
                basepart_ cpu = null;
                basepart_ ram = null;
                basepart_ pcCase = null;
                foreach (var p in Core.SelectedParts)
                {
                    if (p.parttype_.name == "CPU") cpu = p;
                    if (p.parttype_.name == "RAM") ram = p;
                    if (p.parttype_.name == "Case") pcCase = p;
                }

                if (cpu != null && cpu.cpu_.socketid != newPart.motherboard_.socketid)
                {
                    MessageBox.Show("Сокет CPU и платы не совпадают!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }
                if (ram != null && ram.ram_.memorytypeid != newPart.motherboard_.memorytypeid)
                {
                    MessageBox.Show("Тип памяти ОЗУ и платы не совпадает!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }
                if (pcCase != null)
                {
                    bool ok = Core.Context.boardformfactorcase_.Any(p => p.caseid == pcCase.id && p.formfactorid == newPart.motherboard_.formfactorid);
                    if (!ok)
                    {
                        MessageBox.Show("Корпус не поддерживает форм-фактор платы!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return false;
                    }
                }
            }

            if (typeName == "RAM")
            {
                basepart_ mb = null;
                foreach (var p in Core.SelectedParts)
                {
                    if (p.parttype_.name == "Motherboard") mb = p;
                }
                if (mb != null && mb.motherboard_.memorytypeid != newPart.ram_.memorytypeid)
                {
                    MessageBox.Show("Тип памяти несовместим с материнской платой!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }
            }

            if (typeName == "ProcessorCooler")
            {
                basepart_ cpu = null;
                foreach (var p in Core.SelectedParts)
                {
                    if (p.parttype_.name == "CPU") cpu = p;
                }
                if (cpu != null)
                {
                    bool ok = Core.Context.socketprocessorcooler_.Any(p => p.processorcoolerid == newPart.id && p.socketid == cpu.cpu_.socketid);
                    if (!ok)
                    {
                        MessageBox.Show("Кулер не поддерживает сокет CPU!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return false;
                    }
                }
            }

            if (typeName == "Case")
            {
                basepart_ mb = null;
                foreach (var p in Core.SelectedParts)
                {
                    if (p.parttype_.name == "Motherboard") mb = p;
                }
                if (mb != null)
                {
                    bool ok = Core.Context.boardformfactorcase_.Any(p => p.caseid == newPart.id && p.formfactorid == mb.motherboard_.formfactorid);
                    if (!ok)
                    {
                        MessageBox.Show("Корпус не поддерживает форм-фактор платы!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return false;
                    }
                }
            }

            if (typeName == "PowerSupply")
            {
                basepart_ gpu = null;
                foreach (var p in Core.SelectedParts)
                {
                    if (p.parttype_.name == "GPU") gpu = p;
                }
                if (gpu != null)
                {
                    int required = 0;
                    if (gpu.gpu_.recommendpower != null)
                    {
                        required = gpu.gpu_.recommendpower.Value;
                    }
                    if (newPart.powersupply_.power < required)
                    {
                        MessageBox.Show("Мощности БП недостаточно для видеокарты!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return false;
                    }
                }
            }

            if (typeName == "GPU")
            {
                basepart_ psu = null;
                foreach (var p in Core.SelectedParts)
                {
                    if (p.parttype_.name == "PowerSupply") psu = p;
                }
                if (psu != null)
                {
                    int required = 0;
                    if (newPart.gpu_.recommendpower != null)
                    {
                        required = newPart.gpu_.recommendpower.Value;
                    }
                    if (psu.powersupply_.power < required)
                    {
                        MessageBox.Show("Мощности БП недостаточно для видеокарты!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return false;
                    }
                }
            }
            return true;
        }
    }
}
