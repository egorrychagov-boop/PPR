using System;
using System.Windows.Forms;
using ППР.DNSRetailOrders.Models;

namespace ППР
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            User currentUser = null;

            using (Login loginForm = new Login())
            {
                if (loginForm.ShowDialog() != DialogResult.OK)
                    return;
                currentUser = loginForm.CurrentUser;
            }

            Application.Run(new Form1(currentUser));
        }
    }
}
