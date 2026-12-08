using System.Data;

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
