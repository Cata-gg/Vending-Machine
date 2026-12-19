
using System;
using VendingMachine.Business.Interfaces;
namespace VendingMachine.Presentation.PresentationLayer
{
    public class CardPaymentView : DisplayBase, ICardPaymentView
    {
        public string AskForCardNumber()
        {
            DisplayLine(
                "Enter your card number (or press Enter to cancel):",
                ConsoleColor.White);

            return Console.ReadLine() ?? string.Empty;
        }

        public void DisplayInvalidCardNumber()
        {
            DisplayLine("Invalid card number!", ConsoleColor.Red);
        }

        public void DisplayPaymentSuccessful(decimal price)
        {
            DisplayLine(
                $"Payment successful: {price:F2} lei",
                ConsoleColor.Green);
        }
    }
}
