using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading;
using W.Common;
using W.DAL;
using W.Model;

namespace W.BLL
{
    public sealed class SourceSelection
    {
        public List<ItemCopyModel> Items { get; set; }
        public int OwnerGuid { get; set; }
        public int OwnerCount { get; set; }
    }

    public static class ItemCopyMgr
    {
        public const int Pve = 0;
        public const int Pvp = 1;

        private static readonly string[] RequiredColumns =
        {
            "guid", "itemEntry", "owner_guid", "creatorGuid", "giftCreatorGuid", "count", "duration",
            "charges", "flags", "enchantments", "randomPropertyId", "durability", "playedTime", "text",
            "bag", "slot", "name", "class", "level", "talent", "ispvp"
        };

        public static List<Character> GetAllCharacter()
        {
            return new CharacterDAL().GetAllList();
        }

        public static List<Character> GetLevel80Characters()
        {
            return new CharacterDAL().GetLevel80List();
        }

        public static Character GetCharacterInfo(string name)
        {
            return new CharacterDAL().GetEntityByName(name);
        }

        public static void ValidateOptions(int isPvp, int charTalent)
        {
            if (isPvp != Pve && isPvp != Pvp)
                throw new ArgumentOutOfRangeException(nameof(isPvp), "PVP 参数只能是 0（PVE）或 1（PVP）");
            if (charTalent < 1 || charTalent > 3)
                throw new ArgumentOutOfRangeException(nameof(charTalent), "天赋参数只能是 1、2 或 3");
        }

        public static SourceSelection SelectSourceItems(List<ItemCopyModel> list, int classId, int charTalent, int isPvp)
        {
            ValidateOptions(isPvp, charTalent);
            if (list == null) throw new ArgumentNullException(nameof(list));

            var matched = list.Where(x => x.Class == classId && x.Talent == charTalent && x.IsPVP == isPvp).ToList();
            if (matched.Count == 0)
                return new SourceSelection { Items = new List<ItemCopyModel>() };

            var owners = matched
                .GroupBy(x => x.owner_guid)
                .OrderByDescending(g => g.Count())
                .ThenBy(g => g.Key)
                .ToList();
            var chosen = owners[0];
            return new SourceSelection
            {
                Items = chosen.ToList(),
                OwnerGuid = chosen.Key,
                OwnerCount = owners.Count
            };
        }

        public static Dictionary<int, int> BuildGuidMap(IEnumerable<ItemCopyModel> items, ref int nextId)
        {
            var map = new Dictionary<int, int>();
            foreach (var item in items)
            {
                if (item.Guid <= 0)
                    throw new InvalidOperationException("源数据存在无效的物品 guid：" + item.Guid);
                if (map.ContainsKey(item.Guid))
                    throw new InvalidOperationException("源数据存在重复的物品 guid：" + item.Guid);
                map[item.Guid] = nextId++;
            }
            return map;
        }

        public static void ValidateBagReferences(IEnumerable<ItemCopyModel> items, Dictionary<int, int> guidMap)
        {
            foreach (var item in items)
            {
                if (item.Bag != 0 && !guidMap.ContainsKey(item.Bag))
                    throw new InvalidOperationException(
                        $"背包引用缺失：物品 guid={item.Guid} 的 bag={item.Bag} 不在本次复制集合中");
            }
        }

        public static string ItemCopy(string targetName, List<ItemCopyModel> list, int isPvp, int charTalent)
        {
            ValidateOptions(isPvp, charTalent);
            if (list == null) list = GetReadyCopyItemListFromXls();

            using (var conn = Db.OpenConnection())
            {
                var nextId = Math.Max(Character_InventoryDAL.GetMaxId(conn), Item_InstanceDAL.GetMaxId(conn)) + 1;
                return CopyOne(conn, targetName, list, isPvp, charTalent, ref nextId);
            }
        }

        public static string ItemCopyAll(
            IEnumerable<string> targetNames,
            List<ItemCopyModel> list,
            int isPvp,
            int charTalent,
            Action<string> progress,
            CancellationToken ct)
        {
            ValidateOptions(isPvp, charTalent);
            if (list == null) list = GetReadyCopyItemListFromXls();
            var names = targetNames.ToList();

            using (var conn = Db.OpenConnection())
            {
                var nextId = Math.Max(Character_InventoryDAL.GetMaxId(conn), Item_InstanceDAL.GetMaxId(conn)) + 1;
                var ok = 0;
                var failed = 0;
                for (var i = 0; i < names.Count; i++)
                {
                    ct.ThrowIfCancellationRequested();
                    try
                    {
                        var message = CopyOne(conn, names[i], list, isPvp, charTalent, ref nextId);
                        ok++;
                        progress?.Invoke($"[{i + 1}/{names.Count}] 角色名:{names[i]} {message}");
                    }
                    catch (Exception ex)
                    {
                        failed++;
                        progress?.Invoke($"[{i + 1}/{names.Count}] 角色名:{names[i]} 失败：{ex.Message}");
                    }
                }
                return $"全部角色复制完成：成功 {ok} 个，失败 {failed} 个";
            }
        }

        private static string CopyOne(
            IDbConnection conn,
            string targetName,
            List<ItemCopyModel> list,
            int isPvp,
            int charTalent,
            ref int nextId)
        {
            var targetCharEntity = CharacterDAL.GetEntityByName(targetName, conn);
            if (targetCharEntity == null)
                return "角色获取错误：未找到角色 " + targetName;

            var selection = SelectSourceItems(list, targetCharEntity.Class, charTalent, isPvp);
            if (selection.Items.Count == 0)
                return "源角色库无法匹配的正确数据，天赋和职业必须相同";

            var duplicate = selection.Items
                .GroupBy(x => new { x.Bag, x.Slot })
                .FirstOrDefault(g => g.Count() > 1);
            if (duplicate != null)
                throw new InvalidOperationException(
                    $"源数据存在重复槽位：bag={duplicate.Key.Bag}, slot={duplicate.Key.Slot}（{duplicate.Count()} 条）");

            var guidMap = BuildGuidMap(selection.Items, ref nextId);
            ValidateBagReferences(selection.Items, guidMap);

            var inventoryList = new List<Character_Inventory>();
            var itemList = new List<Item_Instance>();
            foreach (var info in selection.Items)
            {
                var newId = guidMap[info.Guid];
                inventoryList.Add(new Character_Inventory
                {
                    Guid = targetCharEntity.Guid,
                    Bag = info.Bag == 0 ? 0 : guidMap[info.Bag],
                    Slot = info.Slot,
                    Item = newId
                });
                itemList.Add(new Item_Instance
                {
                    Guid = newId,
                    ItemEntry = info.ItemEntry,
                    owner_guid = targetCharEntity.Guid,
                    creatorGuid = info.creatorGuid,
                    giftCreatorGuid = info.giftCreatorGuid,
                    count = info.count,
                    duration = info.duration,
                    charges = info.charges,
                    flags = info.flags,
                    enchantments = info.enchantments,
                    randomPropertyId = info.randomPropertyId,
                    durability = info.durability,
                    playedTime = info.playedTime,
                    Text = info.Text
                });
            }

            using (var tx = conn.BeginTransaction())
            {
                try
                {
                    Character_InventoryDAL.DeleteByGuid(targetCharEntity.Guid, conn, tx);
                    Item_InstanceDAL.DeleteByOwnerGuid(targetCharEntity.Guid, conn, tx);
                    Character_InventoryDAL.AddEntities(inventoryList, conn, tx);
                    Item_InstanceDAL.AddEntities(itemList, conn, tx);
                    tx.Commit();
                }
                catch
                {
                    try { tx.Rollback(); } catch { }
                    throw;
                }
            }

            var result = "复制完成，角色名：" + targetName + "，复制记录数：" + selection.Items.Count;
            if (selection.OwnerCount > 1)
                result += $"（该组合有 {selection.OwnerCount} 个源角色，已选用 owner_guid={selection.OwnerGuid}）";
            return result;
        }

        public static string DefaultDataFilePath
        {
            get
            {
                var env = Environment.GetEnvironmentVariable("WOWITEMCOPY_DATA");
                if (!string.IsNullOrWhiteSpace(env)) return env.Trim();
                return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "RCDB.xls");
            }
        }

        public static List<ItemCopyModel> GetReadyCopyItemListFromXls(string path = null)
        {
            path = string.IsNullOrWhiteSpace(path) ? DefaultDataFilePath : path;
            if (!File.Exists(path))
                throw new FileNotFoundException(
                    "找不到数据文件：" + path + "。请确认 RCDB.xls 与程序在同一目录，或设置环境变量 WOWITEMCOPY_DATA 指定路径。", path);

            var dt = NPOIHelper.XlSToDataTable(path, "RCDB", 0);
            if (dt.Rows.Count == 0)
                throw new InvalidOperationException("数据文件为空：" + path);

            var missing = RequiredColumns
                .Where(c => !dt.Columns.Cast<DataColumn>().Any(col => string.Equals(col.ColumnName, c, StringComparison.OrdinalIgnoreCase)))
                .ToList();
            if (missing.Count > 0)
                throw new InvalidOperationException("数据文件缺少列：" + string.Join(", ", missing));

            var list = new List<ItemCopyModel>();
            var rowNo = 1;
            foreach (DataRow row in dt.Rows)
            {
                rowNo++;
                var entity = new ItemCopyModel
                {
                    Guid = FieldHelper.GetRequiredInt(row, "guid", rowNo),
                    ItemEntry = FieldHelper.GetRequiredInt(row, "itemEntry", rowNo),
                    owner_guid = FieldHelper.GetRequiredInt(row, "owner_guid", rowNo),
                    creatorGuid = FieldHelper.GetDataTableInt(row, "creatorGuid"),
                    giftCreatorGuid = FieldHelper.GetDataTableInt(row, "giftCreatorGuid"),
                    count = FieldHelper.GetDataTableInt(row, "count"),
                    duration = FieldHelper.GetDataTableInt(row, "duration"),
                    charges = FieldHelper.GetDataTableString(row, "charges"),
                    flags = FieldHelper.GetDataTableInt(row, "flags"),
                    enchantments = FieldHelper.GetDataTableString(row, "enchantments"),
                    randomPropertyId = FieldHelper.GetDataTableInt(row, "randomPropertyId"),
                    durability = FieldHelper.GetDataTableInt(row, "durability"),
                    playedTime = FieldHelper.GetDataTableInt(row, "playedTime"),
                    Text = FieldHelper.GetDataTableString(row, "text"),
                    Bag = FieldHelper.GetRequiredInt(row, "bag", rowNo),
                    Slot = FieldHelper.GetRequiredInt(row, "slot", rowNo),
                    Account = FieldHelper.GetDataTableInt(row, "account"),
                    Name = FieldHelper.GetDataTableString(row, "name"),
                    Race = FieldHelper.GetDataTableInt(row, "race"),
                    Class = FieldHelper.GetRequiredInt(row, "class", rowNo),
                    Gender = FieldHelper.GetDataTableInt(row, "gender"),
                    Level = FieldHelper.GetDataTableInt(row, "level"),
                    XP = FieldHelper.GetDataTableInt(row, "xp"),
                    Money = FieldHelper.GetDataTableInt(row, "money"),
                    Talent = FieldHelper.GetRequiredInt(row, "talent", rowNo),
                    IsPVP = FieldHelper.GetRequiredInt(row, "ispvp", rowNo)
                };

                if (entity.ItemEntry <= 0)
                    throw new InvalidOperationException($"第 {rowNo} 行 itemEntry 无效：{entity.ItemEntry}");
                if (entity.IsPVP != Pve && entity.IsPVP != Pvp)
                    throw new InvalidOperationException($"第 {rowNo} 行 ispvp 无效：{entity.IsPVP}");
                if (entity.Talent < 1 || entity.Talent > 3)
                    throw new InvalidOperationException($"第 {rowNo} 行 talent 无效：{entity.Talent}");
                list.Add(entity);
            }
            return list;
        }
    }
}
