using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISIP424_Shornikova.WPF.Models
{
    public enum EnemyType
    {
        Goblin,
        Skeleton,
        Mage
    }

    public class Enemy : Entity
    {
        public EnemyType Type { get; set; }
        public int Attack { get; set; }
        public int Defense { get; set; }
        public double CritChance { get; set; }
        public double FreezeChance { get; set; }
        public bool IgnoresDefense { get; set; }

        public Enemy(EnemyType type)
        {
            Type = type;
            switch (type)
            {
                case EnemyType.Goblin:
                    Name = "Гоблин";
                    MaxHp = 30;
                    CurrentHp = 30;
                    Attack = 12;
                    Defense = 3;
                    CritChance = 0.20;
                    ImagePath = "/Assets/goblin.png";
                    break;
                case EnemyType.Skeleton:
                    Name = "Скелет";
                    MaxHp = 40;
                    CurrentHp = 40;
                    Attack = 10;
                    Defense = 5;
                    IgnoresDefense = true;
                    ImagePath = "/Assets/skeleton.png";
                    break;
                case EnemyType.Mage:
                    Name = "Маг";
                    MaxHp = 25;
                    CurrentHp = 25;
                    Attack = 15;
                    Defense = 2;
                    FreezeChance = 0.15;
                    ImagePath = "/Assets/mage.png";
                    break;
            }
        }
    }
}
