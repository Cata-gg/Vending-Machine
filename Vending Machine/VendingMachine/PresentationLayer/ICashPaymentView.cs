
namespace iQuest.VendingMachine.PresentationLayer
{
    internal interface ICashPaymentView
    {
        decimal? AskForMoney();
        void DisplayAmountToPay(decimal price);
        void DisplayInsertedAmount(decimal amount);
        void DisplayChange(int count, string denominationName);
        void DisplayPaymentSuccessful();
    }
}
