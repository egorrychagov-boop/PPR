using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ППР
{
    public static class ClientRepository
    {
        public static DataTable GetAllClients()
        {
            return Db.ExecuteDataTable("SELECT ClientId, LastName + ' ' + FirstName + ' ' + ISNULL(MiddleName, '') AS FullName FROM Clients ORDER BY LastName");
        }
    }
}
