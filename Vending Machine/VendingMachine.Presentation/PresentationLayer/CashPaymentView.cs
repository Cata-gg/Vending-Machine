
using System;
using System.Globalization;
using VendingMachine.Business.Interfaces;
namespace VendingMachine.Presentation.PresentationLayer
{
    public class CashPaymentView : DisplayBase, ICashPaymentView
    {
        public void DisplayAmountToPay(decimal price)
        {
            DisplayLine($"Amount to pay: {price:F2} lei",
                ConsoleColor.Yellow);
        }

        public decimal? AskForMoney()
        {
            while (true)
            {
                DisplayLine("Insert a coin or banknote.", ConsoleColor.White);
                DisplayLine("Type 'cancel' to cancel payment:", ConsoleColor.Gray);

                string input = Console.ReadLine() ?? string.Empty;

                if (string.Equals(input.Trim(), "cancel",
                    StringComparison.OrdinalIgnoreCase))
                {
                    return null;
                }

                input = input.Trim().Replace(',', '.');

                if (!decimal.TryParse(input,
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out decimal money))
                {
                    DisplayLine("Invalid amount!", ConsoleColor.Red);
                    continue;
                }

                if (money <= 0)
                {
                    DisplayLine("Amount must be greater than zero!", ConsoleColor.Red);
                    continue;
                }

                return money;
            }
        }

        public void DisplayInsertedAmount(decimal amount)
        {
            DisplayLine($"Inserted: {amount:F2} lei",
                ConsoleColor.Green);
        }

        public void DisplayChange(int count, string denominationName)
        {
            DisplayLine($"{count} x {denominationName}",
                ConsoleColor.Green);
        }

        public void DisplayPaymentSuccessful()
        {
            DisplayLine("Cash payment successful!",
                ConsoleColor.Green);
        }
    }
}
