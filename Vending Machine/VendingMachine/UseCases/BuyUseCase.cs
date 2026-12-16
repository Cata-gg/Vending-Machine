
using System;
using iQuest.VendingMachine.PresentationLayer;
using iQuest.VendingMachine.Authentication;
using iQuest.VendingMachine.Payment;
namespace iQuest.VendingMachine.UseCases
{
    internal class BuyUseCase : IUseCase
    {
        private readonly IBuyView buyView;
        private readonly IProductRepository productRepository;
        private readonly PaymentUseCase paymentUseCase;
        private readonly IAuthenticationService authenticationService;

        public string Name => "buy";
        public string Description => "Buy a product";
        public bool CanExecute => !authenticationService.IsUserAuthenticated;

        public BuyUseCase(IBuyView buyView,
                          IProductRepository productRepository,
                          PaymentUseCase paymentUseCase,
                          IAuthenticationService authenticationService)
        {
            this.buyView = buyView ?? throw new ArgumentNullException(nameof(buyView));
            this.productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));
            this.paymentUseCase = paymentUseCase ?? throw new ArgumentNullException(nameof(paymentUseCase));
            this.authenticationService = authenticationService ?? throw new ArgumentNullException(nameof(authenticationService));
        }

        public void Execute()
        {
            try
            {
                int column = buyView.RequestProduct();

                Product product = productRepository.GetByColumn(column);

                if (product == null)
                {
                    throw new InvalidColumnException();
                }

                if (product.Quantity == 0)
                {
                    throw new InsufficientStockException();
                }

                paymentUseCase.Execute((decimal)product.Price);

                product.Quantity--;

                buyView.DispenseProduct(product.Name);
            }
            catch (CancelException ex)
            {
                buyView.ShowError(ex.Message);
            }
            catch (InvalidColumnException ex)
            {
                buyView.ShowError(ex.Message);
            }
            catch (InsufficientStockException ex)
            {
                buyView.ShowError(ex.Message);
            }
            catch (PaymentException ex)
            {
                buyView.ShowError(ex.Message);
            }

        }
    }
}
