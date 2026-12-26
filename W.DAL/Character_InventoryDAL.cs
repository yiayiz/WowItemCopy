using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;
using W.Model;

namespace W.DAL
{
    public class Character_InventoryDAL
    {
        private const string InsertSql =
            "INSERT INTO character_inventory(guid, bag, slot, item) VALUES (@guid, @bag, @slot, @item)";

        public IDbConnection OpenConnection()
        {
            return Db.OpenConnection();
        }

        public bool AddEntity(Character_Inventory entity)
        {
            using (var conn = OpenConnection())
            {
                return conn.Execute(InsertSql, ToParam(entity)) > 0;
            }
        }

        public int GetMaxId()
        {
            using (var conn = OpenConnection())
            {
                return GetMaxId(conn);
            }
        }

        public static int GetMaxId(IDbConnection conn, IDbTransaction tx = null)
        {
            return conn.ExecuteScalar<int>("select coalesce(max(item), 0) from character_inventory", transaction: tx);
        }

        public bool DeleteByGuid(int guid)
        {
            using (var conn = OpenConnection())
            {
                return DeleteByGuid(guid, conn, null) > 0;
            }
        }

        public static int DeleteByGuid(int guid, IDbConnection conn, IDbTransaction tx)
        {
            return conn.Execute("DELETE FROM character_inventory WHERE guid = @guid", new { guid }, tx);
        }

        public static int AddEntities(IEnumerable<Character_Inventory> entities, IDbConnection conn, IDbTransaction tx)
        {
            var list = entities.Select(ToParam).ToList();
            if (list.Count == 0) return 0;
            return conn.Execute(InsertSql, list, tx);
        }

        private static object ToParam(Character_Inventory entity)
        {
            return new
            {
                guid = entity.Guid,
                bag = entity.Bag,
                slot = entity.Slot,
                item = entity.Item
            };
        }
    }
}
