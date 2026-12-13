using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISIP424_Shornikova.WPF.Models
{
    public class Player : Entity
    {
        public Weapon EquippedWeapon { get; set; }
        public Armor EquippedArmor { get; set; }
        public bool IsFrozen { get; set; }
        public bool IsDefending { get; set; }

        public int TotalAttack
        {
            get
            {
                if (EquippedWeapon != null)
                {
                    return EquippedWeapon.Damage;
                }
                return 5;
            }
        }

        public int TotalDefense
        {
            get
            {
                if (EquippedArmor != null)
                {
                    return EquippedArmor.Defense;
                }
                return 0;
            }
        }

        public Player()
        {
            Name = "Герой";
            MaxHp = 100;
            CurrentHp = 100;
            EquippedWeapon = new Weapon { Name = "Ржавый меч", Damage = 10 };
            EquippedArmor = new Armor { Name = "Кожаная куртка", Defense = 2 };
        }

        public void HealFull()
        {
            CurrentHp = MaxHp;
        }
    }
}
