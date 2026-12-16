using System;
using System.Collections.Generic;
using System.Text;

namespace iQuest.VendingMachine.Payment
{
    internal class PaymentException : Exception
    {
        public PaymentException(string message) : base(message)
        {
        }
    }
}
