using System;
using System.Configuration;
using System.Data;
using MySql.Data.MySqlClient;

namespace W.DAL
{
    public static class Db
    {
        public static string ConnectionString
        {
            get
            {
                var env = Environment.GetEnvironmentVariable("WOWITEMCOPY_CONNSTR");
                if (!string.IsNullOrWhiteSpace(env)) return env.Trim();

                var cfg = ConfigurationManager.AppSettings["ConnStr"];
                if (string.IsNullOrWhiteSpace(cfg))
                    throw new InvalidOperationException(
                        "未配置数据库连接字符串：请在 WowItemCopy.exe.config 的 appSettings 中设置 ConnStr，或设置环境变量 WOWITEMCOPY_CONNSTR。");
                return cfg;
            }
        }

        public static IDbConnection OpenConnection()
        {
            var connection = new MySqlConnection(ConnectionString);
            connection.Open();
            return connection;
        }
    }
}
