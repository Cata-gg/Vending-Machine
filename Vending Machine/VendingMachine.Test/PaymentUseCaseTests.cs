
using System;
using System.Collections.Generic;
using iQuest.VendingMachine;
using iQuest.VendingMachine.Payment;
using iQuest.VendingMachine.PresentationLayer;
using iQuest.VendingMachine.UseCases;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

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

            cashPaymentMock
                .SetupGet(x => x.Name)
                .Returns("Cash");

            cardPaymentMock
                .SetupGet(x => x.Name)
                .Returns("Credit Card");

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
        public void HavingPaymentUseCase_WhenGettingName_ThenReturnsPayment()
        {
            Assert.AreEqual("payment", paymentUseCase.Name);
        }

        [TestMethod]
        public void HavingPaymentUseCase_WhenGettingDescription_ThenReturnsCorrectDescription()
        {
            Assert.AreEqual("Process payment", paymentUseCase.Description);
        }

        [TestMethod]
        public void HavingAvailablePaymentMethods_WhenCheckingCanExecute_ThenReturnsTrue()
        {
            Assert.IsTrue(paymentUseCase.CanExecute);
        }

        [TestMethod]
        public void HavingNoPaymentMethods_WhenCheckingCanExecute_ThenReturnsFalse()
        {
            PaymentUseCase useCase = new PaymentUseCase(
                buyViewMock.Object,
                new List<IPaymentAlgorithm>());

            Assert.IsFalse(useCase.CanExecute);
        }

        [TestMethod]
        public void HavingNullBuyView_WhenCreatingPaymentUseCase_ThenThrowsArgumentNullException()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() =>
            {
                new PaymentUseCase(null, paymentAlgorithms);
            });
        }

        [TestMethod]
        public void HavingNullPaymentAlgorithms_WhenCreatingPaymentUseCase_ThenThrowsArgumentNullException()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() =>
            {
                new PaymentUseCase(buyViewMock.Object, null);
            });
        }

        [TestMethod]
        public void HavingCashSelected_WhenExecutingPayment_ThenRunsCashPayment()
        {
            buyViewMock
                .Setup(x => x.AskForPaymentMethod(
                    It.IsAny<IEnumerable<PaymentMethod>>()))
                .Returns(1);

            paymentUseCase.Execute(10f);

            cashPaymentMock.Verify(
                x => x.Run(10f),
                Times.Once());

            cardPaymentMock.Verify(
                x => x.Run(It.IsAny<float>()),
                Times.Never());
        }

        [TestMethod]
        public void HavingCardSelected_WhenExecutingPayment_ThenRunsCardPayment()
        {
            buyViewMock
                .Setup(x => x.AskForPaymentMethod(
                    It.IsAny<IEnumerable<PaymentMethod>>()))
                .Returns(2);

            paymentUseCase.Execute(10f);

            cardPaymentMock.Verify(
                x => x.Run(10f),
                Times.Once());

            cashPaymentMock.Verify(
                x => x.Run(It.IsAny<float>()),
                Times.Never());
        }

        [TestMethod]
        public void HavingCancelledPayment_WhenExecutingPayment_ThenThrowsCancelException()
        {
            buyViewMock
                .Setup(x => x.AskForPaymentMethod(
                    It.IsAny<IEnumerable<PaymentMethod>>()))
                .Returns((int?)null);

            Assert.ThrowsExactly<CancelException>(
                () => paymentUseCase.Execute(10f));

            cashPaymentMock.Verify(
                x => x.Run(It.IsAny<float>()),
                Times.Never());

            cardPaymentMock.Verify(
                x => x.Run(It.IsAny<float>()),
                Times.Never());
        }

        [TestMethod]
        public void HavingInvalidPaymentMethod_WhenExecutingPayment_ThenThrowsInvalidOperationException()
        {
            buyViewMock
                .Setup(x => x.AskForPaymentMethod(
                    It.IsAny<IEnumerable<PaymentMethod>>()))
                .Returns(3);

            Assert.ThrowsExactly<InvalidOperationException>(
                () => paymentUseCase.Execute(10f));

            cashPaymentMock.Verify(
                x => x.Run(It.IsAny<float>()),
                Times.Never());

            cardPaymentMock.Verify(
                x => x.Run(It.IsAny<float>()),
                Times.Never());
        }
    }
}
