using System;
using System.Collections.Generic;
using VendingMachine.Business.Models;
using VendingMachine.Business.Interfaces;
using VendingMachine.Business.Exceptions;
namespace VendingMachine.Business.Payment
{
    public class PaymentUseCase
    {
        private readonly List<IPaymentAlgorithm> paymentAlgorithms;
        private readonly IBuyView buyView;

        public PaymentUseCase(
            IBuyView buyView,
            List<IPaymentAlgorithm> paymentAlgorithms)
        {
            this.buyView = buyView
                ?? throw new ArgumentNullException(nameof(buyView));

            this.paymentAlgorithms = paymentAlgorithms
                ?? throw new ArgumentNullException(nameof(paymentAlgorithms));
        }

        public void Execute(decimal price)
        {
            if (paymentAlgorithms.Count == 0)
                throw new InvalidOperationException(
                    "No payment methods available.");

            List<PaymentMethod> methods = new List<PaymentMethod>();

            for (int i = 0; i < paymentAlgorithms.Count; i++)
            {
                methods.Add(new PaymentMethod(i + 1, paymentAlgorithms[i].Name));
            }

            int? selectedId = buyView.AskForPaymentMethod(methods);

            if (selectedId == null)
                throw new CancelException();

            int index = selectedId.Value - 1;

            if (index < 0 || index >= paymentAlgorithms.Count)
                throw new InvalidOperationException(
                    "Invalid payment method.");

            paymentAlgorithms[index].Run(price);
        }
    }
}
