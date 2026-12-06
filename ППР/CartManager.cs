using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ППР
{
    public static class CartManager
    {
        public static List<CartItem> Items { get; set; } = new List<CartItem>();

        public static void Clear()
        {
            Items.Clear();
        }
    }
}
