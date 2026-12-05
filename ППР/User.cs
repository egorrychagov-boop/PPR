using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ППР
{
    namespace DNSRetailOrders.Models
    {
        public class User
        {
            public int UserId { get; set; }
            public string LastName { get; set; }
            public string FirstName { get; set; }
            public string MiddleName { get; set; }
            public string Login { get; set; }
            public string RoleName { get; set; }

            public string FullName
            {
                get
                {
                    string[] parts = new string[] { LastName, FirstName, MiddleName };
                    return string.Join(" ", parts).Trim();
                }
            }

            public bool IsManager
            {
                get { return RoleName == "Менеджер"; }
            }

            public bool IsAdmin
            {
                get { return RoleName == "Администратор"; }
            }

            public bool IsClient
            {
                get { return RoleName == "Клиент"; }
            }
        }
    }
}
