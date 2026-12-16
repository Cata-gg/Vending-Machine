using System;
using System.Collections.Generic;
using System.Text;

namespace VendingMachine.Business.Interfaces
{
    public interface ICardPaymentView
    {
        string AskForCardNumber();
        void DisplayInvalidCardNumber();
        void DisplayPaymentSuccessful(decimal price);
    }
}
