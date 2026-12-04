using System.Collections.Generic;
using iQuest.VendingMachine.Authentication;
using iQuest.VendingMachine.Payment;
using iQuest.VendingMachine.PresentationLayer;
using iQuest.VendingMachine.UseCases;

namespace iQuest.VendingMachine
{
    internal class Bootstrapper
    {
        public void Run()
        {
            VendingMachineApplication vendingMachineApplication = BuildApplication();
            vendingMachineApplication.Run();
        }

        private static VendingMachineApplication BuildApplication()
        {
            MainView mainView = new MainView();
            ShelfView shelfView = new ShelfView();
            LoginView loginView = new LoginView();
            BuyView buyView = new BuyView();

            AuthenticationService authenticationService = new AuthenticationService();
            ProductRepository productRepository = new ProductRepository();

            CashPaymentTerminal cashTerminal = new CashPaymentTerminal();
            CardPaymentTerminal cardTerminal = new CardPaymentTerminal();

            List<IPaymentAlgorithm> paymentAlgorithms =
                new List<IPaymentAlgorithm>
                {
                    new CashPayment(cashTerminal),
                    new CardPayment(cardTerminal)
                };
            PaymentUseCase paymentUseCase =
                new PaymentUseCase(buyView, paymentAlgorithms);

            List<IUseCase> useCases = new List<IUseCase>
            {
                new LookUseCase(shelfView, productRepository),
                new LoginUseCase(authenticationService, loginView),
                new LogoutUseCase(authenticationService),
                new BuyUseCase(
                    buyView,
                    productRepository,
                    paymentUseCase,
                    authenticationService)
            };

            return new VendingMachineApplication(useCases, mainView);
        }
    }
}