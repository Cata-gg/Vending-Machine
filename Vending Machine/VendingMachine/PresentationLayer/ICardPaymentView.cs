using System;
using System.Collections.Generic;
using System.Text;

namespace iQuest.VendingMachine.PresentationLayer
{
    internal interface ICardPaymentView
    {
        string AskForCardNumber();
        void DisplayInvalidCardNumber();
        void DisplayPaymentSuccessful(decimal price);
    }
}
