using System;
using System.Collections.Generic;
using System.Text;

namespace VendingMachine.Business.Models
{   
    public class Product
    {
        public int ColumnId { get; set; }
        public required string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

    }
}
