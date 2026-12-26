using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;
using W.Model;

namespace W.DAL
{
    public class CharacterDAL
    {
        public IDbConnection OpenConnection()
        {
            return Db.OpenConnection();
        }

        public List<Character> GetAllList()
        {
            using (var conn = OpenConnection())
            {
                return conn.Query<Character>("select * from characters").ToList();
            }
        }

        public List<Character> GetLevel80List()
        {
            using (var conn = OpenConnection())
            {
                return conn.Query<Character>("select guid, name, class, level from characters where level = 80").ToList();
            }
        }

        public Character GetEntityByName(string name)
        {
            using (var conn = OpenConnection())
            {
                return GetEntityByName(name, conn);
            }
        }

        public static Character GetEntityByName(string name, IDbConnection conn)
        {
            return conn.Query<Character>("select * from characters where name = @name limit 1", new { name }).SingleOrDefault();
        }
    }
}
