using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace W.Model
{
    public class Talent
    {
        public int ClassId { get; set; }

        /// <summary>
        /// 职业名称
        /// </summary>
        public string ClassName { get; set; }
        /// <summary>
        /// 第一天赋名称
        /// </summary>
        public string FirstTalent { get; set; }
        public string SecondTalent { get; set; }
        public string ThirdTalent { get; set; }

        /// <summary>
        /// 天赋对应的数量  T / H / DPS 为3个
        /// </summary>
        public int TalentTypeNum { get; set; }

        /// <summary>
        /// 是否是Tank职业
        /// </summary>
        public bool IsTank { get; set;  }

        /// <summary>
        /// 是否是治疗职业
        /// </summary>
        public bool IsHealth { get; set;  }

        public Talent()
        {


        }

    }
}
/**

1 then 'ZS'
 when 2 then 'QS'
  when 3 then 'LR'
  when 4 then 'DZ'
  when 5 then 'MS'
  when 6 then 'DK'
  when 7 then 'SM'
  when 8 then 'FS'
  when 9 then 'SS'
  when 11 then 'XD' 

ZS:1[武器] 2[狂怒] 3[防护]
QS:1[神圣] 2[防护] 3[惩戒]
LR:1[野兽控制] 2[射击] 3[生存]
DZ:1[刺杀] 2[战斗] 3[敏锐]
MS:1[戒律] 2[神圣] 3[暗影]
DK:1[鲜血] 2[冰霜] 3[邪恶]
SM:1[元素] 2[增强] 3[恢复]
FS:1[奥术] 2[火焰] 3[冰霜]
SS:1[痛苦] 2[恶魔知识] 3[毁灭]
XD:1[平衡] 2[野性战斗] 3[恢复]
    ***/
