using System;
using System.Collections.Generic;
using System.Text;

namespace VendingMachine.Business.Payment
{
    internal class PaymentException : Exception
    {
        public PaymentException(string message) : base(message)
        {
        }
    }
}
