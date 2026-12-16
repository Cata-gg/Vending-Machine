
using VendingMachine.Presentation.PresentationLayer;
using System;
using System.Collections.Generic;
using VendingMachine.Business.Authentication;
using VendingMachine.Business.Interfaces;
using VendingMachine.Business.Payment;
using VendingMachine.Business.UseCases;
using VendingMachine.DataAccess.InMemory;
using VendingMachine.DataAccess.LiteDB;
using VendingMachine.DataAccess.MySQL;
using VendingMachine.Presentation;

namespace VendingMachine
{
    internal class Bootstrapper
    {
        public void Run()
        {
            IProductRepository repository = CreateProductRepository();

            try
            {
                VendingMachineApplication vendingMachineApplication =
                    BuildApplication(repository);

                vendingMachineApplication.Run();
            }
            finally
            {
                (repository as IDisposable)?.Dispose();
            }
        }

        private static VendingMachineApplication BuildApplication(IProductRepository productRepository)
        {
            MainView mainView = new MainView();
            ShelfView shelfView = new ShelfView();
            LoginView loginView = new LoginView();
            BuyView buyView = new BuyView();

            AuthenticationService authenticationService =
                new AuthenticationService();

            List<IPaymentAlgorithm> paymentAlgorithms =
                new List<IPaymentAlgorithm>
                {
                    new CashPayment(new CashPaymentView()),
                    new CardPayment(new CardPaymentView())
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
        private static IProductRepository CreateProductRepository()
        {
            string repositoryType = "LiteDB";

            switch (repositoryType)
            {
                case "InMemory":
                    return new InMemoryProductRepository();

                case "LiteDB":
                    return new LiteDbProductRepository();

                case "MySQL":
                    return new MySqlProductRepository();

                default:
                    throw new InvalidOperationException(
                        "Unknown repository type.");
            }
        }
    }
}
