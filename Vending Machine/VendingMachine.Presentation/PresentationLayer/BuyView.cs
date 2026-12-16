using System;
using System.Collections.Generic;
using System.Linq;
using VendingMachine.Business.Exceptions;
using VendingMachine.Business.Interfaces;
using VendingMachine.Business.Payment;
namespace VendingMachine.Presentation.PresentationLayer
{
    public class BuyView : DisplayBase, IBuyView
    {
        public int RequestProduct()
        {
            Console.Write("Enter product column (0 to cancel): ");

            int column;

            while (!int.TryParse(Console.ReadLine(), out column) || column < 0)
            {
                Console.Write("Invalid input. Enter a positive number: ");
            }

            if (column == 0)
            {
                throw new CancelException();
            }

            return column;
        }

        public void DispenseProduct(string productName)
        {
            Console.WriteLine($"Dispensing {productName}...");
        }

        public void ShowError(string message)
        {
            Console.WriteLine(message);
        }

        public int? AskForPaymentMethod(IEnumerable<PaymentMethod> paymentMethods)
        {
            Console.WriteLine("\nSelect payment method:");

            foreach (PaymentMethod method in paymentMethods)
            {
                Console.WriteLine($"{method.Id}. {method.Name}");
            }

            Console.WriteLine("0. Cancel");

            while (true)
            {
                Console.Write("Your choice: ");
                string input = Console.ReadLine() ?? string.Empty;

                if (input == "0")
                    return null;
                
                if (int.TryParse(input, out int selectedId) &&
                    paymentMethods.Any(method => method.Id == selectedId))
                {
                    return selectedId;
                }

                Console.WriteLine("Invalid selection. Try again.");
            }
        }
    }
}
