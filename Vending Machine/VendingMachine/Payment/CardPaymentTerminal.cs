using System;
using System.Collections.Generic;
using System.Text;

namespace iQuest.VendingMachine.Payment
{
    internal class CardPaymentTerminal
    {
        public string AskForCardNumber()
        {
            Console.WriteLine("Enter your card number:");

            return Console.ReadLine() ?? string.Empty;
        }
    }
}
