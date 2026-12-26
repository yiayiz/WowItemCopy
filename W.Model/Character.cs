using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace W.Model
{
    public class Character
    {
        public int Guid { get; set; }
        public int Account { get; set; }
        public string  Name { get; set; }
        public int Race { get; set; }
        public int Class { get; set; }
        public int Gender { get; set; }
        public int Level { get; set; }
        public int XP { get; set; }
        public int Money { get; set; }
        public int Talent { get; set; }

        public int Status { get; set; }
        
    }
}
