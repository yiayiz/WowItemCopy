using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace W.Model
{
    public class ItemCopyModel
    { 

        /// <summary>
        /// Item Guid
        /// </summary>
        public int Guid { get; set; }
        public int Account { get; set; }
        public string Name { get; set; }
        public int Race { get; set; }
        public int Class { get; set; }
        public int Gender { get; set; }
        public int Level { get; set; }
        public int XP { get; set; }
        public int Money { get; set; }
         
        public int Talent { get; set; }

        /// <summary>
        /// 是否是pvp，1是pvp  0是pve
        /// </summary>
        public int IsPVP { get; set; }

        public int Bag { get; set; }

        public int Slot { get; set; } 
         
        public int Char_Race { get; set; }
        public int Char_Class { get; set; }
        public int Char_Talent { get; set; }
         
        public int ItemEntry { get; set; }
        /// <summary>
        /// Character Guid
        /// </summary>
        public int owner_guid { get; set; }
        public int creatorGuid { get; set; }
        public int giftCreatorGuid { get; set; }
        public int count { get; set; }
        public int duration { get; set; }
        public string charges { get; set; }
        public int flags { get; set; }
        public string enchantments { get; set; }
        public int randomPropertyId { get; set; }
        public int durability { get; set; }
        public int playedTime { get; set; }
        public string Text { get; set; } 
        public int Status { get; set; }

    }
}
