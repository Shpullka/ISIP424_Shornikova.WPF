using ISIP424_Shornikova.WPF.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISIP424_Shornikova.WPF.Services
{
    public class GameGenerator
    {
        private readonly Random _rnd = new Random();

        public bool IsChestRoom()
        {
            return _rnd.Next(2) == 0;
        }

        public List<Enemy> GenerateEnemies(int floor)
        {
            if (floor % 10 == 0)
            {
                List<Enemy> bossList = new List<Enemy>();
                bossList.Add(GenerateBoss());
                return bossList;
            }

            int count = _rnd.Next(1, 4);
            List<Enemy> enemies = new List<Enemy>();
            for (int i = 0; i < count; i++)
            {
                EnemyType type = GetRandomEnemyType();
                enemies.Add(new Enemy(type));
            }
            return enemies;
        }

        private EnemyType GetRandomEnemyType()
        {
            int roll = _rnd.Next(3);
            if (roll == 0)
            {
                return EnemyType.Goblin;
            }
            if (roll == 1)
            {
                return EnemyType.Skeleton;
            }
            return EnemyType.Mage;
        }

        private Boss GenerateBoss()
        {
            int choice = _rnd.Next(4);
            switch (choice)
            {
                case 0:
                    return new Boss("ВВГ", EnemyType.Goblin, 2.0, 1.5, 1.2, 0.10, 0);
                case 1:
                    return new Boss("Ковальский", EnemyType.Skeleton, 2.5, 1.3, 1.4, 0, 0);
                case 2:
                    return new Boss("Архимаг C++", EnemyType.Mage, 1.8, 1.6, 1.1, 0, 0.10);
                default:
                    return new Boss("Пестов С--", EnemyType.Skeleton, 1.3, 1.8, 0.6, 0, 0.15);
            }
        }

        public Items GenerateChestItem()
        {
            int type = _rnd.Next(3);
            if (type == 0)
            {
                return new HealthPotion { Name = "Зелье восстановления HP" };
            }
            if (type == 1)
            {
                string[] names = { "Стальной меч", "Секира берсерка", "Клинок паладина", "Кинжал теней" };
                return new Weapon
                {
                    Name = names[_rnd.Next(names.Length)],
                    Damage = _rnd.Next(12, 28)
                };
            }
            else
            {
                string[] names = { "Кольчуга", "Латный доспех", "Броня рыцаря", "Чешуйчатый панцирь" };
                return new Armor
                {
                    Name = names[_rnd.Next(names.Length)],
                    Defense = _rnd.Next(4, 15)
                };
            }
        }
    }
}
