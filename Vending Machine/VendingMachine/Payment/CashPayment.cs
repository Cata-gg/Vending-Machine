using System;
using iQuest.VendingMachine;

namespace iQuest.VendingMachine.Payment
{
    internal class CashPayment : IPaymentAlgorithm
    {
        private readonly CashPaymentTerminal terminal;

        public string Name => "Cash";

        public CashPayment(CashPaymentTerminal terminal)
        {
            this.terminal = terminal
                ?? throw new ArgumentNullException(nameof(terminal));
        }

        public void Run(float price)
        {
            float insertedMoney = 0;

            Console.WriteLine($"Amount to pay: {price:F2} lei");

            while (insertedMoney < price)
            {
                float? money = terminal.AskForMoney();

                if (money == null)
                {
                    if (insertedMoney > 0)
                        terminal.GiveBackChange(insertedMoney);

                    throw new CancelException();
                }

                insertedMoney += money.Value;

                Console.WriteLine($"Inserted: {insertedMoney:F2} lei");
            }

            float change = insertedMoney - price;

            if (change > 0)
                terminal.GiveBackChange(change);

            Console.WriteLine("Cash payment successful!");
        }
    }
}