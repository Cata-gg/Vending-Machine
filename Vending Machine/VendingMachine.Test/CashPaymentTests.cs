
using VendingMachine;
using VendingMachine.Presentation;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Globalization;
using VendingMachine.Business.Exceptions;
using VendingMachine.Business.Interfaces;
using VendingMachine.Business.Payment;

namespace VendingMachine.Test
{
    [TestClass]
    public class CashPaymentTests
    {
        private Mock<ICashPaymentView> viewMock;
        private CashPayment payment;

        private CultureInfo originalCulture;

        [TestInitialize]
        public void Setup()
        {
            originalCulture = CultureInfo.CurrentCulture;
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

            viewMock = new Mock<ICashPaymentView>();
            payment = new CashPayment(viewMock.Object);
        }

        [TestCleanup]
        public void Cleanup()
        {
            CultureInfo.CurrentCulture = originalCulture;
        }

        [TestMethod]
        public void HavingExactAmount_WhenPayingCash_ThenPaymentSucceeds()
        {
            viewMock.SetupSequence(x => x.AskForMoney())
                .Returns(1m)
                .Returns(1m);

            payment.Run(2m);

            viewMock.Verify(
                x => x.DisplayAmountToPay(2m), Times.Once());

            viewMock.Verify(
                x => x.DisplayPaymentSuccessful(), Times.Once());

            viewMock.Verify(
                x => x.DisplayChange(
                    It.IsAny<int>(), It.IsAny<string>()), Times.Never());
        }

        [TestMethod]
        public void HavingExtraMoney_WhenPayingCash_ThenReturnsChange()
        {
            viewMock.Setup(x => x.AskForMoney()).Returns(10m);

            payment.Run(7m);

            viewMock.Verify(
                x => x.DisplayChange(3, "1 leu"), Times.Once());

            viewMock.Verify(
                x => x.DisplayPaymentSuccessful(), Times.Once());
        }

        [TestMethod]
        public void HavingCancelledPayment_WhenMoneyWasInserted_ThenReturnsAllMoney()
        {
            viewMock.SetupSequence(x => x.AskForMoney())
                .Returns(1m)
                .Returns((decimal?)null);

            Assert.ThrowsExactly<CancelException>(
                () => payment.Run(5m));

            viewMock.Verify(
                x => x.DisplayChange(1, "1 leu"), Times.Once());

            viewMock.Verify(
                x => x.DisplayPaymentSuccessful(), Times.Never());
        }

        [TestMethod]
        public void HavingCancelledPayment_WhenNoMoneyWasInserted_ThenDoesNotReturnChange()
        {
            viewMock.Setup(x => x.AskForMoney())
                .Returns((decimal?)null);

            Assert.ThrowsExactly<CancelException>(
                () => payment.Run(5m));

            viewMock.Verify(
                x => x.DisplayChange(
                    It.IsAny<int>(), It.IsAny<string>()), Times.Never());
        }

        [TestMethod]
        public void HavingFractionalChange_WhenPayingCash_ThenReturnsExactChange()
        {
            viewMock.Setup(x => x.AskForMoney()).Returns(10m);

            payment.Run(9.34m);

            viewMock.Verify(
                x => x.DisplayChange(1, "50 bani"), Times.Once());

            viewMock.Verify(
                x => x.DisplayChange(1, "10 bani"), Times.Once());

            viewMock.Verify(
                x => x.DisplayChange(1, "5 bani"), Times.Once());

            viewMock.Verify(
                x => x.DisplayChange(1, "1 ban"), Times.Once());
        }
    }
}
