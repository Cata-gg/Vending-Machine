using System;
using System.Collections.Generic;
using System.Text;

namespace VendingMachine.Business.Exceptions
{
    public class CancelException : Exception
    {
        public CancelException()
            : base("Purchase cancelled.")
        {
        }
    }
}
