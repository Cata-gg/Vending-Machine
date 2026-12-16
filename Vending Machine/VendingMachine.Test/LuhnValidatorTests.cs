
using Microsoft.VisualStudio.TestTools.UnitTesting;
using VendingMachine.Business.Payment;
namespace VendingMachine.Test
{
    [TestClass]
    public class LuhnValidatorTests
    {
        [TestMethod]
        public void HavingValidCardNumber_WhenCheckingLuhn_ThenReturnsTrue()
        {
            string cardNumber = "79927398713";

            bool result = LuhnValidator.IsValid(cardNumber);

            Assert.IsTrue(result);
        }

        [TestMethod]
        public void HavingInvalidCardNumber_WhenCheckingLuhn_ThenReturnsFalse()
        {
            string cardNumber = "79927398714";

            bool result = LuhnValidator.IsValid(cardNumber);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void HavingEmptyCardNumber_WhenCheckingLuhn_ThenReturnsFalse()
        {
            bool result = LuhnValidator.IsValid("");

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void HavingNullCardNumber_WhenCheckingLuhn_ThenReturnsFalse()
        {
            bool result = LuhnValidator.IsValid(null);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void HavingNonNumericCardNumber_WhenCheckingLuhn_ThenReturnsFalse()
        {
            string cardNumber = "ABC123456";

            bool result = LuhnValidator.IsValid(cardNumber);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void HavingCardNumberWithSpaces_WhenCheckingLuhn_ThenReturnsFalse()
        {
            string cardNumber = "7992 7398 713";

            bool result = LuhnValidator.IsValid(cardNumber);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void HavingValidSixteenDigitCardNumber_WhenCheckingLuhn_ThenReturnsTrue()
        {
            string cardNumber = "4532015112830366";

            bool result = LuhnValidator.IsValid(cardNumber);

            Assert.IsTrue(result);
        }

        [TestMethod]
        public void HavingZeroAsCardNumber_WhenValidating_ThenReturnsFalse()
        {
            Assert.IsFalse(LuhnValidator.IsValid("0"));
        }

        [TestMethod]
        public void HavingValidCardNumberWithSpaces_WhenValidating_ThenReturnsTrue()
        {
            Assert.IsTrue(LuhnValidator.IsValid("7992 7398 713"));
        }

        [TestMethod]
        public void HavingCardNumberShorterThan12Digits_WhenValidating_ThenReturnsFalse()
        {
            Assert.IsFalse(LuhnValidator.IsValid("12345678901"));
        }

        [TestMethod]
        public void HavingCardNumberLongerThan19Digits_WhenValidating_ThenReturnsFalse()
        {
            Assert.IsFalse(LuhnValidator.IsValid("12345678901234567890"));
        }
    }
}
