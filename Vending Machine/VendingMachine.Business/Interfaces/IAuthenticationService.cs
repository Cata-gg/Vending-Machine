namespace VendingMachine.Business.Interfaces
{
    public interface IAuthenticationService
    {
        bool IsUserAuthenticated { get; }

        void Login(string password);

        void Logout();
    }
}