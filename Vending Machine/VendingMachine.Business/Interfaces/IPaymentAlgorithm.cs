namespace VendingMachine.Business.Interfaces
{
    public interface IPaymentAlgorithm
    {
        string Name { get; }
        void Run(decimal price);
    }
}