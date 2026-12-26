using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using W.Model; 

namespace W.BLL
{
    public class TalentMgr
    {

        public static List<Talent> GetAllClassTalent()
        { 
            List<Talent> list = new List<Talent>();

            list.Add(new Talent()
            {
                ClassId = 1,
                ClassName = "战士",
                FirstTalent = "武器",
                SecondTalent = "狂怒",
                ThirdTalent = "防护",
                TalentTypeNum = 2,
                IsTank = true,
                IsHealth = false
            });
            list.Add(new Talent()
            {
                ClassId = 2,
                ClassName = "圣骑士",
                FirstTalent = "神圣",
                SecondTalent = "防护",
                ThirdTalent = "惩戒",
                TalentTypeNum = 3,
                IsTank = true,
                IsHealth = true
            });
            list.Add(new Talent()
            {
                ClassId = 3,
                ClassName = "猎人",
                FirstTalent = "野兽控制",
                SecondTalent = "射击",
                ThirdTalent = "生存",
                TalentTypeNum = 1,
                IsTank = false,
                IsHealth = false
            });
            list.Add(new Talent()
            {
                ClassId = 4,
                ClassName = "盗贼",
                FirstTalent = "刺杀",
                SecondTalent = "战斗",
                ThirdTalent = "敏锐",
                TalentTypeNum = 1,
                IsTank = false,
                IsHealth = false
            });
            list.Add(new Talent()
            {
                ClassId = 5,
                ClassName = "牧师",
                FirstTalent = "戒律",
                SecondTalent = "神圣",
                ThirdTalent = "暗影",
                TalentTypeNum = 2,
                IsTank = false,
                IsHealth = true
            });
            list.Add(new Talent()
            {
                ClassId = 6,
                ClassName = "死亡骑士",
                FirstTalent = "鲜血",
                SecondTalent = "冰霜",
                ThirdTalent = "邪恶",
                TalentTypeNum = 2,
                IsTank = true,
                IsHealth = false
            });

            list.Add(new Talent()
            {
                ClassId = 7,
                ClassName = "萨满",
                FirstTalent = "元素",
                SecondTalent = "增强",
                ThirdTalent = "恢复",
                TalentTypeNum = 2,
                IsTank = false ,
                IsHealth = true
            });

            list.Add(new Talent()
            {
                ClassId = 8,
                ClassName = "法师",
                FirstTalent = "奥术",
                SecondTalent = "火焰",
                ThirdTalent = "冰霜",
                TalentTypeNum = 1,
                IsTank = false,
                IsHealth = false
            });
            list.Add(new Talent()
            {
                ClassId = 9,
                ClassName = "术士",
                FirstTalent = "痛苦",
                SecondTalent = "恶魔知识",
                ThirdTalent = "毁灭",
                TalentTypeNum = 1,
                IsTank = false,
                IsHealth = false
            });
            list.Add(new Talent()
            {
                ClassId = 11,
                ClassName = "德鲁伊",
                FirstTalent = "平衡",
                SecondTalent = "野性战斗",
                ThirdTalent = "恢复",
                TalentTypeNum = 3,
                IsTank = true,
                IsHealth = true
            });
            return list;
        }

        public static string GetClassNameByClassId(int classid)
        {
            var alllist = GetAllClassTalent();
            var entity = alllist.Where(x => x.ClassId == classid).SingleOrDefault(); 
            return  entity !=null ? entity.ClassName :string.Empty ;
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
