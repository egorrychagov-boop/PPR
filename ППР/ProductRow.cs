using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ППР
{
    public class ProductRow
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string Manufacturer { get; set; }
        public string CategoryName { get; set; }
        public string Composition { get; set; }
        public decimal Price { get; set; }
        public decimal PriceWithDiscount { get; set; }
        public int TotalQuantity { get; set; }
        public byte[] ImageData { get; set; }
        public bool HasDiscount { get; set; }
    }
}
