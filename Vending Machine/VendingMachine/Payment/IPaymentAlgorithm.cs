namespace iQuest.VendingMachine.Payment
{
    internal interface IPaymentAlgorithm
    {
        string Name { get; }
        void Run(decimal price);
    }
}