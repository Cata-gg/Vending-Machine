using System.Collections.Generic;
using VendingMachine.Business.Payment;
using System.Collections.Generic;
namespace VendingMachine.Business.Interfaces
{
    public interface IBuyView
    {
        int RequestProduct();

        void DispenseProduct(string productName);

        void ShowError(string message);

        int? AskForPaymentMethod(IEnumerable<PaymentMethod> paymentMethods);
    }
}
