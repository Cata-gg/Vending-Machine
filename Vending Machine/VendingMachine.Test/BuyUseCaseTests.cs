
using System;
using System.Collections.Generic;
using VendingMachine;
using VendingMachine.Presentation;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using VendingMachine.Business.Exceptions;
using VendingMachine.Business.Interfaces;
using VendingMachine.Business.Models;
using VendingMachine.Business.Payment;
using VendingMachine.Business.UseCases;

namespace VendingMachine.Test
{
    [TestClass]
    public class BuyUseCaseTests
    {
        private Mock<IBuyView> buyViewMock;
        private Mock<IProductRepository> repositoryMock;
        private Mock<IPaymentAlgorithm> paymentAlgorithmMock;
        private Mock<IAuthenticationService> authenticationMock;

        private PaymentUseCase paymentUseCase;

        [TestInitialize]
        public void Setup()
        {
            buyViewMock = new Mock<IBuyView>();
            repositoryMock = new Mock<IProductRepository>();
            paymentAlgorithmMock = new Mock<IPaymentAlgorithm>();
            authenticationMock = new Mock<IAuthenticationService>();

            paymentAlgorithmMock
                .SetupGet(x => x.Name)
                .Returns("Cash");

            buyViewMock
                .Setup(x => x.AskForPaymentMethod(
                    It.IsAny<IEnumerable<PaymentMethod>>()))
                .Returns(1);

            paymentUseCase = new PaymentUseCase(
                buyViewMock.Object,
                new List<IPaymentAlgorithm>
                {
                    paymentAlgorithmMock.Object
                });
        }

        private BuyUseCase CreateBuyUseCase()
        {
            return new BuyUseCase(
                buyViewMock.Object,
                repositoryMock.Object,
                paymentUseCase,
                authenticationMock.Object);
        }

        [TestMethod]
        public void HavingNotAuthenticatedUser_WhenTryingToBuy_ThenReturnsTrue()
        {
            authenticationMock
                .Setup(x => x.IsUserAuthenticated)
                .Returns(false);

            BuyUseCase useCase = CreateBuyUseCase();

            Assert.IsTrue(useCase.CanExecute);
        }

        [TestMethod]
        public void HavingAuthenticatedUser_WhenTryingToBuy_ThenReturnsFalse()
        {
            authenticationMock
                .Setup(x => x.IsUserAuthenticated)
                .Returns(true);

            BuyUseCase useCase = CreateBuyUseCase();

            Assert.IsFalse(useCase.CanExecute);
        }

        [TestMethod]
        public void HavingAvailableProduct_WhenBuyingProduct_ThenDispensesProduct()
        {
            Product product = new Product
            {
                ColumnId = 1,
                Name = "Cola",
                Price = 2.5m,
                Quantity = 5
            };

            buyViewMock
                .Setup(x => x.RequestProduct())
                .Returns(1);

            repositoryMock
                .Setup(x => x.GetByColumn(1))
                .Returns(product);

            BuyUseCase useCase = CreateBuyUseCase();

            useCase.Execute();

            paymentAlgorithmMock.Verify(
                x => x.Run(2.5m),
                Times.Once());

            buyViewMock.Verify(
                x => x.DispenseProduct("Cola"),
                Times.Once());
        }

        [TestMethod]
        public void HavingAvailableProduct_WhenBuyingProduct_ThenDecreasesQuantity()
        {
            Product product = new Product
            {
                ColumnId = 1,
                Name = "Cola",
                Price = 2,
                Quantity = 5
            };

            buyViewMock
                .Setup(x => x.RequestProduct())
                .Returns(1);

            repositoryMock
                .Setup(x => x.GetByColumn(1))
                .Returns(product);

            BuyUseCase useCase = CreateBuyUseCase();

            useCase.Execute();

            Assert.AreEqual(4, product.Quantity);

            repositoryMock.Verify(
                x => x.Update(It.Is<Product>(
                    p => p.ColumnId == 1 && p.Quantity == 4)),
                Times.Once());
        }

        [TestMethod]
        public void HavingInsufficientStock_WhenBuyingProduct_ThenDoesNotProcessPayment()
        {
            Product product = new Product
            {
                ColumnId = 1,
                Name = "Cola",
                Price = 2m,
                Quantity = 0
            };

            buyViewMock
                .Setup(x => x.RequestProduct())
                .Returns(1);

            repositoryMock
                .Setup(x => x.GetByColumn(1))
                .Returns(product);

            BuyUseCase useCase = CreateBuyUseCase();

            useCase.Execute();

            buyViewMock.Verify(
                x => x.ShowError(
                    It.Is<string>(message =>
                        !string.IsNullOrWhiteSpace(message))),
                Times.Once());

            paymentAlgorithmMock.Verify(
                x => x.Run(It.IsAny<decimal>()),
                Times.Never());

            buyViewMock.Verify(
                x => x.DispenseProduct(It.IsAny<string>()),
                Times.Never());

            Assert.AreEqual(0, product.Quantity);

            repositoryMock.Verify(
                x => x.Update(It.IsAny<Product>()),
                Times.Never());
        }

        [TestMethod]
        public void HavingCancelledPurchase_WhenCancellingPurchase_ThenDoesNotProcessPayment()
        {
            buyViewMock
                .Setup(x => x.RequestProduct())
                .Throws(new CancelException());

            BuyUseCase useCase = CreateBuyUseCase();

            useCase.Execute();

            buyViewMock.Verify(
                x => x.ShowError(
                    It.Is<string>(message =>
                        !string.IsNullOrWhiteSpace(message))),
                Times.Once());

            repositoryMock.Verify(
                x => x.GetByColumn(It.IsAny<int>()),
                Times.Never());

            paymentAlgorithmMock.Verify(
                x => x.Run(It.IsAny<decimal>()),
                Times.Never());

            buyViewMock.Verify(
                x => x.DispenseProduct(It.IsAny<string>()),
                Times.Never());
        }

        [TestMethod]
        public void HavingInvalidColumn_WhenSelectingProduct_ThenDoesNotProcessPayment()
        {
            buyViewMock
                .Setup(x => x.RequestProduct())
                .Returns(99);

            repositoryMock
                .Setup(x => x.GetByColumn(99))
                .Throws(new InvalidColumnException());

            BuyUseCase useCase = CreateBuyUseCase();

            useCase.Execute();

            buyViewMock.Verify(
                x => x.ShowError(
                    It.Is<string>(message =>
                        !string.IsNullOrWhiteSpace(message))),
                Times.Once());

            repositoryMock.Verify(
                x => x.GetByColumn(99),
                Times.Once());

            paymentAlgorithmMock.Verify(
                x => x.Run(It.IsAny<decimal>()),
                Times.Never());

            buyViewMock.Verify(
                x => x.DispenseProduct(It.IsAny<string>()),
                Times.Never());
        }

        [TestMethod]
        public void HavingNullBuyView_WhenCreatingBuyUseCase_ThenThrowsArgumentNullException()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() =>
            {
                new BuyUseCase(
                    null,
                    repositoryMock.Object,
                    paymentUseCase,
                    authenticationMock.Object);
            });
        }

        [TestMethod]
        public void HavingNullProductRepository_WhenCreatingBuyUseCase_ThenThrowsArgumentNullException()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() =>
            {
                new BuyUseCase(
                    buyViewMock.Object,
                    null,
                    paymentUseCase,
                    authenticationMock.Object);
            });
        }

        [TestMethod]
        public void HavingNullPaymentUseCase_WhenCreatingBuyUseCase_ThenThrowsArgumentNullException()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() =>
            {
                new BuyUseCase(
                    buyViewMock.Object,
                    repositoryMock.Object,
                    null,
                    authenticationMock.Object);
            });
        }

        [TestMethod]
        public void HavingNullAuthenticationService_WhenCreatingBuyUseCase_ThenThrowsArgumentNullException()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() =>
            {
                new BuyUseCase(
                    buyViewMock.Object,
                    repositoryMock.Object,
                    paymentUseCase,
                    null);
            });
        }

        [TestMethod]
        public void HavingFailedPayment_WhenBuyingProduct_ThenDoesNotDispenseProduct()
        {
            Product product = new Product
            {
                ColumnId = 1,
                Name = "Cola",
                Price = 2,
                Quantity = 5
            };

            buyViewMock
                .Setup(x => x.RequestProduct())
                .Returns(1);

            repositoryMock
                .Setup(x => x.GetByColumn(1))
                .Returns(product);

            paymentAlgorithmMock
                .Setup(x => x.Run(2m))
                .Throws(new Exception("Payment failed"));

            BuyUseCase useCase = CreateBuyUseCase();

            Assert.ThrowsExactly<Exception>(
                () => useCase.Execute());

            buyViewMock.Verify(
                x => x.DispenseProduct(It.IsAny<string>()),
                Times.Never());

            Assert.AreEqual(5, product.Quantity);

            repositoryMock.Verify(
                x => x.Update(It.IsAny<Product>()),
                Times.Never());
        }

        [TestMethod]
        public void HavingBuyUseCase_WhenGettingName_ThenReturnsBuy()
        {
            BuyUseCase useCase = CreateBuyUseCase();

            string result = useCase.Name;

            Assert.AreEqual("buy", result);
        }

        [TestMethod]
        public void HavingBuyUseCase_WhenGettingDescription_ThenReturnsCorrectDescription()
        {
            BuyUseCase useCase = CreateBuyUseCase();

            string result = useCase.Description;

            Assert.AreEqual("Buy a product", result);
        }

        [TestMethod]
        public void HavingNonexistentProduct_WhenBuyingProduct_ThenDoesNotProcessPayment()
        {
            buyViewMock
                .Setup(x => x.RequestProduct())
                .Returns(99);

            repositoryMock
                .Setup(x => x.GetByColumn(99))
                .Throws(new InvalidColumnException());

            BuyUseCase useCase = CreateBuyUseCase();

            useCase.Execute();

            buyViewMock.Verify(
                x => x.ShowError(
                    It.Is<string>(message =>
                        !string.IsNullOrWhiteSpace(message))),
                Times.Once());

            repositoryMock.Verify(
                x => x.GetByColumn(99),
                Times.Once());

            paymentAlgorithmMock.Verify(
                x => x.Run(It.IsAny<decimal>()),
                Times.Never());

            buyViewMock.Verify(
                x => x.DispenseProduct(It.IsAny<string>()),
                Times.Never());
        }
    }
}
