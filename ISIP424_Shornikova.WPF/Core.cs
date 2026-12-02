using ISIP424_Shornikova.WPF.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISIP424_Shornikova.WPF
{
    public static class Core
    {
        public static ComputerBDEntities Context = new ComputerBDEntities();
        public static List<basepart_> SelectedParts = new List<basepart_>();
        public static List<basepart_> AllPaths = new List<basepart_>();
    }
}
