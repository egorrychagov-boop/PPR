using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ППР
{
    public class CartItem
    {
        public int ProductItemId { get; set; } 
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string SizeValue { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public int MaxAvailable { get; set; } 

        public decimal TotalPrice
        {
            get { return Quantity * UnitPrice; }
        }
    }
}
