using System;
using System.Collections.Generic;
using System.Text;

namespace VendingMachine.Business.Exceptions
{
    public class InsufficientStockException : Exception
    {
        public InsufficientStockException()
            : base("Product is out of stock.")
        {
        }
    }
}