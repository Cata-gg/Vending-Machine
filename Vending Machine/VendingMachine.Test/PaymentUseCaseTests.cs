
using System;
using System.Collections.Generic;
using VendingMachine;
using VendingMachine.Presentation;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using VendingMachine.Business.Exceptions;
using VendingMachine.Business.Interfaces;
using VendingMachine.Business.Payment;
using VendingMachine.Business.UseCases;

namespace VendingMachine.Test
{
    [TestClass]
    public class PaymentUseCaseTests
    {
        private Mock<IBuyView> buyViewMock;
        private Mock<IPaymentAlgorithm> cashPaymentMock;
        private Mock<IPaymentAlgorithm> cardPaymentMock;

        private List<IPaymentAlgorithm> paymentAlgorithms;
        private PaymentUseCase paymentUseCase;

        [TestInitialize]
        public void Setup()
        {
            buyViewMock = new Mock<IBuyView>();
            cashPaymentMock = new Mock<IPaymentAlgorithm>();
            cardPaymentMock = new Mock<IPaymentAlgorithm>();

            cashPaymentMock.SetupGet(x => x.Name).Returns("Cash");
            cardPaymentMock.SetupGet(x => x.Name).Returns("Credit Card");

            paymentAlgorithms = new List<IPaymentAlgorithm>
            {
                cashPaymentMock.Object,
                cardPaymentMock.Object
            };

            paymentUseCase = new PaymentUseCase(
                buyViewMock.Object,
                paymentAlgorithms);
        }

        [TestMethod]
        public void HavingNoPaymentMethods_WhenExecutingPayment_ThenThrowsInvalidOperationException()
        {
            PaymentUseCase useCase = new PaymentUseCase(
                buyViewMock.Object,
                new List<IPaymentAlgorithm>());

            Assert.ThrowsExactly<InvalidOperationException>(
                () => useCase.Execute(10m));

            buyViewMock.Verify(
                x => x.AskForPaymentMethod(
                    It.IsAny<IEnumerable<PaymentMethod>>()),
                Times.Never());
        }

        [TestMethod]
        public void HavingNullBuyView_WhenCreatingPaymentUseCase_ThenThrowsArgumentNullException()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() =>
                new PaymentUseCase(null, paymentAlgorithms));
        }

        [TestMethod]
        public void HavingNullPaymentAlgorithms_WhenCreatingPaymentUseCase_ThenThrowsArgumentNullException()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() =>
                new PaymentUseCase(buyViewMock.Object, null));
        }

        [TestMethod]
        public void HavingCashSelected_WhenExecutingPayment_ThenRunsCashPayment()
        {
            buyViewMock.Setup(x => x.AskForPaymentMethod(
                It.IsAny<IEnumerable<PaymentMethod>>()))
                .Returns(1);

            paymentUseCase.Execute(10m);

            cashPaymentMock.Verify(x => x.Run(10m), Times.Once());
            cardPaymentMock.Verify(
                x => x.Run(It.IsAny<decimal>()), Times.Never());
        }

        [TestMethod]
        public void HavingCardSelected_WhenExecutingPayment_ThenRunsCardPayment()
        {
            buyViewMock.Setup(x => x.AskForPaymentMethod(
                It.IsAny<IEnumerable<PaymentMethod>>()))
                .Returns(2);

            paymentUseCase.Execute(10m);

            cardPaymentMock.Verify(x => x.Run(10m), Times.Once());
            cashPaymentMock.Verify(
                x => x.Run(It.IsAny<decimal>()), Times.Never());
        }

        [TestMethod]
        public void HavingCancelledPayment_WhenExecutingPayment_ThenThrowsCancelException()
        {
            buyViewMock.Setup(x => x.AskForPaymentMethod(
                It.IsAny<IEnumerable<PaymentMethod>>()))
                .Returns((int?)null);

            Assert.ThrowsExactly<CancelException>(
                () => paymentUseCase.Execute(10m));

            cashPaymentMock.Verify(
                x => x.Run(It.IsAny<decimal>()), Times.Never());
            cardPaymentMock.Verify(
                x => x.Run(It.IsAny<decimal>()), Times.Never());
        }

        [TestMethod]
        public void HavingInvalidPaymentMethod_WhenExecutingPayment_ThenThrowsInvalidOperationException()
        {
            buyViewMock.Setup(x => x.AskForPaymentMethod(
                It.IsAny<IEnumerable<PaymentMethod>>()))
                .Returns(3);

            Assert.ThrowsExactly<InvalidOperationException>(
                () => paymentUseCase.Execute(10m));

            cashPaymentMock.Verify(
                x => x.Run(It.IsAny<decimal>()), Times.Never());
            cardPaymentMock.Verify(
                x => x.Run(It.IsAny<decimal>()), Times.Never());
        }
    }
}
