using System.Collections.Generic;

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
