using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISIP424_Shornikova.WPF.Models
{
    public class Boss : Enemy
    {
        public class Boss : Enemy
        {
            public Boss(string bossName, EnemyType baseRace, double hpMult, double atkMult, double defMult, double bonusCrit = 0, double bonusFreeze = 0) : base(baseRace)
            {
                Name = "БОСС: " + bossName + " (" + Name + ")";

                int parsedHp;
                if (int.TryParse((MaxHp * hpMult).ToString("0"), out parsedHp))
                {
                    MaxHp = parsedHp;
                }
                CurrentHp = MaxHp;

                int parsedAtk;
                if (int.TryParse((Attack * atkMult).ToString("0"), out parsedAtk))
                {
                    Attack = parsedAtk;
                }

                int parsedDef;
                if (int.TryParse((Defense * defMult).ToString("0"), out parsedDef))
                {
                    Defense = parsedDef;
                }

                CritChance = CritChance + bonusCrit;
                FreezeChance = FreezeChance + bonusFreeze;
                ImagePath = "/Assets/boss.png";
            }
        }
    }
}
