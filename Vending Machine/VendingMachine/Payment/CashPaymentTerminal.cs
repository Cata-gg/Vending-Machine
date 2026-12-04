using System;
using System.Globalization;

namespace iQuest.VendingMachine.Payment
{
    internal class CashPaymentTerminal
    {
        private readonly decimal[] denominations =
        {
            500m, 200m, 100m, 50m, 10m, 5m,
            1m, 0.50m, 0.10m, 0.05m, 0.01m
        };

        private readonly string[] denominationNames =
        {
            "500 lei", "200 lei", "100 lei", "50 lei",
            "10 lei", "5 lei", "1 leu", "50 bani",
            "10 bani", "5 bani", "1 ban"
        };

        public float? AskForMoney()
        {
            while (true)
            {
                Console.WriteLine("Insert a coin or banknote.");
                Console.WriteLine("Type 'cancel' to cancel payment:");

                string input = Console.ReadLine();

                if (string.Equals(input?.Trim(), "cancel",
                    StringComparison.OrdinalIgnoreCase))
                {
                    return null;
                }

                input = input?.Trim().Replace(',', '.');

                if (!decimal.TryParse(input,
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out decimal money))
                {
                    Console.WriteLine("Invalid amount!");
                    continue;
                }

                if (Array.Exists(denominations,
                    denomination => denomination == money))
                {
                    return (float)money;
                }

                Console.WriteLine("Invalid coin/banknote denomination!");
            }
        }

        public void GiveBackChange(float amount)
        {
            decimal remaining = Math.Round((decimal)amount, 2);

            if (remaining <= 0)
                return;

            Console.WriteLine($"Returning {remaining:F2} lei:");

            for (int i = 0; i < denominations.Length; i++)
            {
                int count = (int)(remaining / denominations[i]);

                if (count > 0)
                {
                    Console.WriteLine(
                        $"{count} x {denominationNames[i]}");

                    remaining -= count * denominations[i];
                    remaining = Math.Round(remaining, 2);
                }
            }
        }
    }
}