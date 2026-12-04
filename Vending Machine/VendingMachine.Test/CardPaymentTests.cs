
using System;
using System.IO;
using iQuest.VendingMachine.Payment;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace VendingMachine.Test
{
    [TestClass]
    [DoNotParallelize]
    public class CardPaymentTests
    {
        [TestMethod]
        public void HavingValidCardNumber_WhenPayingByCard_ThenPaymentSucceeds()
        {
            TextReader originalInput = Console.In;
            TextWriter originalOutput = Console.Out;

            try
            {
                Console.SetIn(new StringReader("79927398713"));

                StringWriter output = new StringWriter();
                Console.SetOut(output);

                CardPayment payment =
                    new CardPayment(new CardPaymentTerminal());

                payment.Run(10f);

                Assert.IsTrue(
                    output.ToString().Contains("Payment successful"));
            }
            finally
            {
                Console.SetIn(originalInput);
                Console.SetOut(originalOutput);
            }
        }

        [TestMethod]
        public void HavingInvalidCardNumber_WhenPayingByCard_ThenThrowsInvalidOperationException()
        {
            TextReader originalInput = Console.In;
            TextWriter originalOutput = Console.Out;

            try
            {
                Console.SetIn(new StringReader("79927398714"));

                CardPayment payment =
                    new CardPayment(new CardPaymentTerminal());

                Assert.ThrowsExactly<InvalidOperationException>(
                    () => payment.Run(10f));
            }
            finally
            {
                Console.SetIn(originalInput);
                Console.SetOut(originalOutput);
            }
        }

        [TestMethod]
        public void HavingEmptyCardNumber_WhenPayingByCard_ThenThrowsInvalidOperationException()
        {
            TextReader originalInput = Console.In;
            TextWriter originalOutput = Console.Out;

            try
            {
                Console.SetIn(new StringReader(""));

                CardPayment payment =
                    new CardPayment(new CardPaymentTerminal());

                Assert.ThrowsExactly<InvalidOperationException>(
                    () => payment.Run(10f));
            }
            finally
            {
                Console.SetIn(originalInput);
                Console.SetOut(originalOutput);
            }
        }
    }
}
