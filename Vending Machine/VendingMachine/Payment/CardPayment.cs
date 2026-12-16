
using System;
using iQuest.VendingMachine.PresentationLayer;

namespace iQuest.VendingMachine.Payment
{
    internal class CardPayment : IPaymentAlgorithm
    {
        private readonly ICardPaymentView view;

        public string Name => "Credit Card";

        public CardPayment(ICardPaymentView view)
        {
            this.view = view
                ?? throw new ArgumentNullException(nameof(view));
        }



        public void Run(decimal price)
        {
            while (true)
            {
                string cardNumber = view.AskForCardNumber();

                if (string.IsNullOrWhiteSpace(cardNumber))
                    throw new CancelException();

                if (!LuhnValidator.IsValid(cardNumber))
                {
                    view.DisplayInvalidCardNumber();
                    continue;
                }

                view.DisplayPaymentSuccessful(price);
                return;
            }
        }


    }
}
