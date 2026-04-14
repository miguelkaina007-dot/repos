using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pokemon
{
    public class Pokemon
    {
        public int height { get; set; }
        public int weight { get; set; }
        public AbilitySlot[] abilities { get; set; }
    }
    public class AbilitySlot
    {
        public Ability ability { get; set; }
    }
    public class Ability
    {
        public string name { get; set; }
    }
}



  


