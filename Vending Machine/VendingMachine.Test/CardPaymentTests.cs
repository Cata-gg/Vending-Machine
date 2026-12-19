
using VendingMachine;
using VendingMachine.Presentation;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using VendingMachine.Business.Exceptions;
using VendingMachine.Business.Interfaces;
using VendingMachine.Business.Payment;

namespace VendingMachine.Test
{
    [TestClass]
    public class CardPaymentTests
    {
        private Mock<ICardPaymentView> viewMock;
        private CardPayment payment;

        [TestInitialize]
        public void Setup()
        {
            viewMock = new Mock<ICardPaymentView>();
            payment = new CardPayment(viewMock.Object);
        }

        [TestMethod]
        public void HavingValidCardNumber_WhenPayingByCard_ThenPaymentSucceeds()
        {
            viewMock
                .Setup(x => x.AskForCardNumber())
                .Returns("79927398713");

            payment.Run(10m);

            viewMock.Verify(
                x => x.DisplayPaymentSuccessful(10m),
                Times.Once());
        }

        [TestMethod]
        public void HavingInvalidCardNumber_WhenRetrying_ThenPaymentSucceeds()
        {
            viewMock
                .SetupSequence(x => x.AskForCardNumber())
                .Returns("79927398714")
                .Returns("79927398713");

            payment.Run(10m);

            viewMock.Verify(
                x => x.DisplayInvalidCardNumber(),
                Times.Once());

            viewMock.Verify(
                x => x.DisplayPaymentSuccessful(10m),
                Times.Once());
        }

        [TestMethod]
        public void HavingEmptyCardNumber_WhenPayingByCard_ThenThrowsCancelException()
        {
            viewMock
                .Setup(x => x.AskForCardNumber())
                .Returns("");

            Assert.ThrowsExactly<CancelException>(
                () => payment.Run(10m));

            viewMock.Verify(
                x => x.DisplayPaymentSuccessful(It.IsAny<decimal>()),
                Times.Never());
        }

        [TestMethod]
        public void HavingWhitespaceCardNumber_WhenPayingByCard_ThenThrowsCancelException()
        {
            viewMock
                .Setup(x => x.AskForCardNumber())
                .Returns("   ");

            Assert.ThrowsExactly<CancelException>(
                () => payment.Run(10m));

            viewMock.Verify(
                x => x.DisplayPaymentSuccessful(It.IsAny<decimal>()),
                Times.Never());
        }

        [TestMethod]
        public void HavingInvalidCardNumber_WhenCancelling_ThenThrowsCancelException()
        {
            viewMock
                .SetupSequence(x => x.AskForCardNumber())
                .Returns("79927398714")
                .Returns("");

            Assert.ThrowsExactly<CancelException>(
                () => payment.Run(10m));

            viewMock.Verify(
                x => x.DisplayInvalidCardNumber(),
                Times.Once());

            viewMock.Verify(
                x => x.DisplayPaymentSuccessful(It.IsAny<decimal>()),
                Times.Never());
        }
    }
}
