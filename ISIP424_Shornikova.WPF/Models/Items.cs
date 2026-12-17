using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ISIP424_Shornikova.WPF.Models
{
    public abstract class Items
    {
        public string Name { get; set; }
        public abstract string Description { get; }
    }

    public class Weapon : Items
    {
        public int Damage { get; set; }
        public override string Description
        {
            get { return Name + " (Атака: +" + Damage + ")"; }
        }
    }

    public class Armor : Items
    {
        public int Defense { get; set; }
        public override string Description
        {
            get { return Name + " (Защита: +" + Defense + ")"; }
        }
    }

    public class HealthPotion : Items
    {
        public override string Description
        {
            get { return Name + " (Полное лечение HP)"; }
        }
    }
}
