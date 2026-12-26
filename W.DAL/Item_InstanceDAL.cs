using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;
using W.Model;

namespace W.DAL
{
    public class Item_InstanceDAL
    {
        private const string InsertSql = @"INSERT INTO item_instance (
                        guid, itemEntry, owner_guid, creatorGuid, giftCreatorGuid, count, duration,
                        charges, flags, enchantments, randomPropertyId, durability, playedTime, text) VALUES (
                        @guid, @itemEntry, @owner_guid, @creatorGuid, @giftCreatorGuid, @count, @duration,
                        @charges, @flags, @enchantments, @randomPropertyId, @durability, @playedTime, @text)";

        public IDbConnection OpenConnection()
        {
            return Db.OpenConnection();
        }

        public bool AddEntity(Item_Instance entity)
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
            return conn.ExecuteScalar<int>("select coalesce(max(guid), 0) from item_instance", transaction: tx);
        }

        public bool DeleteByOwnerGuid(int owner_guid)
        {
            using (var conn = OpenConnection())
            {
                return DeleteByOwnerGuid(owner_guid, conn, null) > 0;
            }
        }

        public static int DeleteByOwnerGuid(int owner_guid, IDbConnection conn, IDbTransaction tx)
        {
            return conn.Execute("DELETE FROM item_instance WHERE owner_guid = @guid", new { guid = owner_guid }, tx);
        }

        public static int AddEntities(IEnumerable<Item_Instance> entities, IDbConnection conn, IDbTransaction tx)
        {
            var list = entities.Select(ToParam).ToList();
            if (list.Count == 0) return 0;
            return conn.Execute(InsertSql, list, tx);
        }

        private static object ToParam(Item_Instance entity)
        {
            return new
            {
                guid = entity.Guid,
                itemEntry = entity.ItemEntry,
                owner_guid = entity.owner_guid,
                creatorGuid = entity.creatorGuid,
                giftCreatorGuid = entity.giftCreatorGuid,
                count = entity.count,
                duration = entity.duration,
                charges = entity.charges,
                flags = entity.flags,
                enchantments = entity.enchantments,
                randomPropertyId = entity.randomPropertyId,
                durability = entity.durability,
                playedTime = entity.playedTime,
                text = entity.Text
            };
        }
    }
}
