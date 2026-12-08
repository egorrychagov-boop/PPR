using System;
using System.Data;
using System.Data.SqlClient;
using ППР.DNSRetailOrders.Models;

namespace ППР
{
    public static class AuthRepository
    {
        public static User Login(string login)
        {
            const string sql = @"SELECT u.UserId, u.LastName, u.FirstName, u.MiddleName, u.Login, r.RoleName FROM Users u JOIN Roles r ON r.RoleId = u.RoleId WHERE u.Login = @Login";

            DataTable table = Db.ExecuteDataTable(sql, new SqlParameter("@Login", login));

            if (table.Rows.Count == 0)
                return null;

            DataRow row = table.Rows[0];
            User user = new User
            {
                UserId = (int)row["UserId"],
                LastName = row["LastName"].ToString(),
                FirstName = row["FirstName"].ToString(),
                MiddleName = row["MiddleName"] == DBNull.Value ? null : row["MiddleName"].ToString(),
                Login = row["Login"].ToString(),
                RoleName = row["RoleName"].ToString()
            };
            return user;
        }
    }
}
