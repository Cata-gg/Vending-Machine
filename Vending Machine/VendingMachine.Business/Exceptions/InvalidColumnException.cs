using System;
using System.Collections.Generic;
using System.Text;

namespace VendingMachine.Business.Exceptions
{
    public class InvalidColumnException : Exception
    {
        public InvalidColumnException()
            : base("Invalid product column.")
        {
        }
    }
}