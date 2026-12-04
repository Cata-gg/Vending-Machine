
using System;
using System.IO;
using iQuest.VendingMachine;
using iQuest.VendingMachine.Payment;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace VendingMachine.Test
{
    [TestClass]
    [DoNotParallelize]
    public class CashPaymentTests
    {
        [TestMethod]
        public void HavingExactAmount_WhenPayingCash_ThenPaymentSucceeds()
        {
            TextReader originalInput = Console.In;
            TextWriter originalOutput = Console.Out;

            try
            {
                Console.SetIn(new StringReader("1\n1\n"));

                StringWriter output = new StringWriter();
                Console.SetOut(output);

                CashPayment payment =
                    new CashPayment(new CashPaymentTerminal());

                payment.Run(2f);

                Assert.IsTrue(
                    output.ToString().Contains("Cash payment successful"));
            }
            finally
            {
                Console.SetIn(originalInput);
                Console.SetOut(originalOutput);
            }
        }

        [TestMethod]
        public void HavingExtraMoney_WhenPayingCash_ThenReturnsChange()
        {
            TextReader originalInput = Console.In;
            TextWriter originalOutput = Console.Out;

            try
            {
                Console.SetIn(new StringReader("10\n"));

                StringWriter output = new StringWriter();
                Console.SetOut(output);

                CashPayment payment =
                    new CashPayment(new CashPaymentTerminal());

                payment.Run(7f);

                Assert.IsTrue(
                    output.ToString().Contains("Returning 3.00 lei"));

                Assert.IsTrue(
                    output.ToString().Contains("3 x 1 leu"));
            }
            finally
            {
                Console.SetIn(originalInput);
                Console.SetOut(originalOutput);
            }
        }

        [TestMethod]
        public void HavingCancelledPayment_WhenMoneyWasInserted_ThenReturnsAllMoney()
        {
            TextReader originalInput = Console.In;
            TextWriter originalOutput = Console.Out;

            try
            {
                Console.SetIn(new StringReader("1\ncancel\n"));

                StringWriter output = new StringWriter();
                Console.SetOut(output);

                CashPayment payment =
                    new CashPayment(new CashPaymentTerminal());

                Assert.ThrowsExactly<CancelException>(
                    () => payment.Run(5f));

                Assert.IsTrue(
                    output.ToString().Contains("Returning 1.00 lei"));

                Assert.IsTrue(
                    output.ToString().Contains("1 x 1 leu"));
            }
            finally
            {
                Console.SetIn(originalInput);
                Console.SetOut(originalOutput);
            }
        }

        [TestMethod]
        public void HavingInvalidDenomination_WhenInsertingMoney_ThenRejectsIt()
        {
            TextReader originalInput = Console.In;
            TextWriter originalOutput = Console.Out;

            try
            {
                Console.SetIn(new StringReader("3\n1\n1\n"));

                StringWriter output = new StringWriter();
                Console.SetOut(output);

                CashPayment payment =
                    new CashPayment(new CashPaymentTerminal());

                payment.Run(2f);

                Assert.IsTrue(
                    output.ToString().Contains(
                        "Invalid coin/banknote denomination!"));

                Assert.IsTrue(
                    output.ToString().Contains("Cash payment successful"));
            }
            finally
            {
                Console.SetIn(originalInput);
                Console.SetOut(originalOutput);
            }
        }

        [TestMethod]
        public void HavingFractionalChange_WhenPayingCash_ThenReturnsRealCoins()
        {
            TextReader originalInput = Console.In;
            TextWriter originalOutput = Console.Out;

            try
            {
                Console.SetIn(new StringReader("10\n"));

                StringWriter output = new StringWriter();
                Console.SetOut(output);

                CashPayment payment =
                    new CashPayment(new CashPaymentTerminal());

                payment.Run(9.34f);

                string result = output.ToString();

                Assert.IsTrue(result.Contains("1 x 50 bani"));
                Assert.IsTrue(result.Contains("1 x 10 bani"));
                Assert.IsTrue(result.Contains("1 x 5 bani"));
                Assert.IsTrue(result.Contains("1 x 1 ban"));
            }
            finally
            {
                Console.SetIn(originalInput);
                Console.SetOut(originalOutput);
            }
        }
    }
}
