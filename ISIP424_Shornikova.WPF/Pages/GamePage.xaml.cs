using ISIP424_Shornikova.WPF.Models;
using ISIP424_Shornikova.WPF.Services;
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
    public class RoomVisualItem
    {
        public string Name { get; set; }
        public string StatusText { get; set; }
        public string ImagePath { get; set; }
    }

    public partial class GamePage : Page
    {
        private readonly Player _player = new Player();
        private readonly GameGenerator _generator = new GameGenerator();
        private readonly BattleService _battleService = new BattleService();

        private int _floor = 0;
        private List<Enemy> _currentEnemies = new List<Enemy>();
        private Items _currentChestItem;

        public GamePage()
        {
            InitializeComponent();
            UpdatePlayerStatsUI();
            NextFloor();
        }

        private void NextFloor()
        {
            _floor++;
            FloorText.Text = "Этаж: " + _floor;
            EventLogList.Items.Insert(0, "Этаж " + _floor);

            if (_floor % 10 != 0 && _generator.IsChestRoom())
            {
                SetupChestRoom();
            }
            else
            {
                SetupBattleRoom();
            }
        }

        private void SetupChestRoom()
        {
            RoomTitle.Text = "Вы нашли сундук!";
            _currentChestItem = _generator.GenerateChestItem();

            string comparisonText = _currentChestItem.Description;

            if (_currentChestItem is Weapon newWeapon)
            {
                comparisonText = "Найдено: " + newWeapon.Description + "\nТекущее: " + _player.EquippedWeapon.Description;
            }
            else if (_currentChestItem is Armor newArmor)
            {
                comparisonText = "Найдено: " + newArmor.Description + "\nТекущее: " + _player.EquippedArmor.Description;
            }

            List<RoomVisualItem> chestList = new List<RoomVisualItem>();
            chestList.Add(new RoomVisualItem
            {
                Name = "Сундук с сокровищами",
                StatusText = comparisonText,
                ImagePath = "/Assets/chest.png"
            });
            RoomEntitiesList.ItemsSource = chestList;

            if (_currentChestItem is HealthPotion)
            {
                _player.HealFull();
                UpdatePlayerStatsUI();
                EventLogList.Items.Insert(0, "Выпало " + _currentChestItem.Name + ". Здоровье полностью восстановлено!");
                SetButtonsState(false, false);
            }
            else
            {
                EventLogList.Items.Insert(0, "В сундуке: " + _currentChestItem.Description);
                SetButtonsState(false, true);
            }
        }

        private void SetupBattleRoom()
        {
            _currentEnemies = _generator.GenerateEnemies(_floor);
            if (_floor % 10 == 0)
            {
                RoomTitle.Text = "БИТВА С БОССОМ!";
            }
            else
            {
                RoomTitle.Text = "Враги в комнате (" + _currentEnemies.Count + ")";
            }

            string enemyNames = "";
            for (int i = 0; i < _currentEnemies.Count; i++)
            {
                enemyNames = enemyNames + _currentEnemies[i].Name;
                if (i < _currentEnemies.Count - 1)
                {
                    enemyNames = enemyNames + ", ";
                }
            }
            EventLogList.Items.Insert(0, "Встречены враги: " + enemyNames);

            RefreshEnemiesUI();
            SetButtonsState(true, false);
        }

        private void RefreshEnemiesUI()
        {
            List<RoomVisualItem> items = new List<RoomVisualItem>();
            foreach (Enemy enemy in _currentEnemies)
            {
                if (enemy.IsAlive)
                {
                    items.Add(new RoomVisualItem
                    {
                        Name = enemy.Name,
                        StatusText = "HP: " + enemy.CurrentHp + "/" + enemy.MaxHp + " | АТК: " + enemy.Attack + " | ЗАЩ: " + enemy.Defense,
                        ImagePath = enemy.ImagePath
                    });
                }
            }
            RoomEntitiesList.ItemsSource = items;
        }

        private void BtnAttack_Click(object sender, RoutedEventArgs e)
        {
            Enemy target = null;
            foreach (Enemy enemy in _currentEnemies)
            {
                if (enemy.IsAlive)
                {
                    target = enemy;
                    break;
                }
            }

            if (target == null)
            {
                return;
            }

            string resultText = _battleService.PlayerAttack(_player, target);
            EventLogList.Items.Insert(0, resultText);
            ProcessEndOfTurn();
        }

        private void BtnDefend_Click(object sender, RoutedEventArgs e)
        {
            string resultText = _battleService.PlayerDefend(_player);
            EventLogList.Items.Insert(0, resultText);
            ProcessEndOfTurn();
        }

        private void ProcessEndOfTurn()
        {
            List<Enemy> aliveEnemies = new List<Enemy>();
            foreach (Enemy enemy in _currentEnemies)
            {
                if (enemy.IsAlive)
                {
                    aliveEnemies.Add(enemy);
                }
            }

            if (aliveEnemies.Count == 0)
            {
                EventLogList.Items.Insert(0, "Все враги повержены!");
                NextFloor();
                return;
            }

            List<string> enemyMessages = _battleService.EnemiesTurn(_player, aliveEnemies);
            foreach (string msg in enemyMessages)
            {
                EventLogList.Items.Insert(0, msg);
            }

            UpdatePlayerStatsUI();
            RefreshEnemiesUI();

            if (!_player.IsAlive)
            {
                NavigationService.Navigate(new GameOverPage(_floor));
            }
        }

        private void BtnTakeItem_Click(object sender, RoutedEventArgs e)
        {
            if (_currentChestItem is Weapon newWeapon)
            {
                _player.EquippedWeapon = newWeapon;
                EventLogList.Items.Insert(0, "Вы взяли оружие: " + newWeapon.Description);
            }
            else if (_currentChestItem is Armor newArmor)
            {
                _player.EquippedArmor = newArmor;
                EventLogList.Items.Insert(0, "Вы надели доспех: " + newArmor.Description);
            }

            UpdatePlayerStatsUI();
            NextFloor();
        }

        private void BtnDropItem_Click(object sender, RoutedEventArgs e)
        {
            if (BtnTakeItem.Visibility == Visibility.Visible)
            {
                EventLogList.Items.Insert(0, "Вы выбросили предмет");
            }
            else
            {
                EventLogList.Items.Insert(0, "Вы пошли дальше");
            }
            NextFloor();
        }

        private void UpdatePlayerStatsUI()
        {
            HpBar.Value = _player.CurrentHp;
            HpText.Text = _player.CurrentHp + " / " + _player.MaxHp;
            WeaponText.Text = "Оружие: " + _player.EquippedWeapon.Description;
            ArmorText.Text = "Доспехи: " + _player.EquippedArmor.Description;
        }

        private void SetButtonsState(bool isBattle, bool canTakeItem)
        {
            if (isBattle)
            {
                BtnAttack.Visibility = Visibility.Visible;
                BtnDefend.Visibility = Visibility.Visible;
                BtnTakeItem.Visibility = Visibility.Collapsed;
                BtnDropItem.Visibility = Visibility.Collapsed;
            }
            else
            {
                BtnAttack.Visibility = Visibility.Collapsed;
                BtnDefend.Visibility = Visibility.Collapsed;
                if (canTakeItem)
                {
                    BtnTakeItem.Visibility = Visibility.Visible;
                    BtnDropItem.Content = "Выбросить";
                }
                else
                {
                    BtnTakeItem.Visibility = Visibility.Collapsed;
                    BtnDropItem.Content = "Идти дальше";
                }
                BtnDropItem.Visibility = Visibility.Visible;
            }
        }
    }
}
