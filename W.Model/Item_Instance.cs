using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace W.Model
{
    public  class Item_Instance
    {
        public int Guid { get; set; }
        public int ItemEntry { get; set; }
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
