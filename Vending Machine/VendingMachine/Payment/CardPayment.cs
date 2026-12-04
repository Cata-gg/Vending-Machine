using System;
using System.Collections.Generic;
using System.Text;

namespace iQuest.VendingMachine.Payment
{
    internal class CardPayment : IPaymentAlgorithm
    {
        private readonly CardPaymentTerminal terminal;

        public string Name => "Credit Card";

        public CardPayment(CardPaymentTerminal terminal)
        {
            this.terminal = terminal
                ?? throw new ArgumentNullException(nameof(terminal));
        }

        public void Run(float price)
        {
            string cardNumber = terminal.AskForCardNumber();

            if (!LuhnValidator.IsValid(cardNumber))
            {
                throw new InvalidOperationException("Invalid card number!");
            }

            Console.WriteLine($"Payment successful: {price:F2} lei");
        }
    }
}
