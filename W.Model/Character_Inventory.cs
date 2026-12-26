using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace W.Model
{
    public class Character_Inventory
    {
        public int Guid { get; set; }

        public int Bag { get; set;  }

        public int Slot { get; set;  }

        public int Item { get; set;  }

        public int Status { get; set;  }


        public int Char_Race { get; set;  }
        public int Char_Class { get; set; }
        public int Char_Talent { get; set; }

    }
}
