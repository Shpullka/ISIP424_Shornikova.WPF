using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISIP424_Shornikova.WPF.Models
{
    public abstract class Entity
    {
        public string Name { get; set; }
        public int MaxHp { get; set; }
        public int CurrentHp { get; set; }
        public string ImagePath { get; set; }

        public bool IsAlive
        {
            get { return CurrentHp > 0; }
        }

        public void TakeDamage(int amount)
        {
            if (amount > 0)
            {
                if (amount >= CurrentHp)
                {
                    CurrentHp = 0;
                }
                else
                {
                    CurrentHp -= amount;
                }
            }
        }
    }
}
