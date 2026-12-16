using System;
using VendingMachine.Business.Exceptions;
using VendingMachine.Business.Interfaces;


namespace VendingMachine.Business.Payment
{
    public class CashPayment : IPaymentAlgorithm
    {
        private readonly ICashPaymentView view;

        private readonly (decimal Value, string Name)[] denominations =
        {
            (500m, "500 lei"),
            (200m, "200 lei"),
            (100m, "100 lei"),
            (50m, "50 lei"),
            (10m, "10 lei"),
            (5m, "5 lei"),
            (1m, "1 leu"),
            (0.50m, "50 bani"),
            (0.10m, "10 bani"),
            (0.05m, "5 bani"),
            (0.01m, "1 ban")
        };

        public string Name => "Cash";

        public CashPayment(ICashPaymentView view)
        {
            this.view = view
                ?? throw new ArgumentNullException(nameof(view));
        }

        public void Run(decimal price)
        {
            decimal insertedMoney = 0;

            view.DisplayAmountToPay(price);

            while (insertedMoney < price)
            {
                decimal? money = view.AskForMoney();

                if (money == null)
                {
                    if (insertedMoney > 0)
                        ReturnChange(insertedMoney);

                    throw new CancelException();
                }

                if (!IsValidDenomination(money.Value))
                    throw new InvalidOperationException("Invalid denomination.");

                insertedMoney += money.Value;

                view.DisplayInsertedAmount(insertedMoney);
            }

            decimal change = insertedMoney - price;

            if (change > 0)
                ReturnChange(change);

            view.DisplayPaymentSuccessful();
        }

        private bool IsValidDenomination(decimal money)
        {
            foreach (var denomination in denominations)
            {
                if (denomination.Value == money)
                    return true;
            }

            return false;
        }

        private void ReturnChange(decimal amount)
        {
            decimal remaining = amount;

            foreach (var denomination in denominations)
            {
                int count = (int)(remaining / denomination.Value);

                if (count > 0)
                {
                    view.DisplayChange(count, denomination.Name);
                    remaining -= count * denomination.Value;
                }
            }
        }
    }
}
