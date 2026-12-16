using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace iQuest.VendingMachine.Payment
{
    internal static class LuhnValidator
    {
        public static bool IsValid(string cardNumber)
        {
            if (string.IsNullOrWhiteSpace(cardNumber))
                return false;

            cardNumber = new string(
                cardNumber.Where(c => !char.IsWhiteSpace(c)).ToArray());

            if (cardNumber.Length < 12 || cardNumber.Length > 19)
                return false;

            if (!cardNumber.All(char.IsDigit))
                return false;

            int sum = 0;
            bool doubleDigit = false;

            for (int i = cardNumber.Length - 1; i >= 0; i--)
            {
                int digit = cardNumber[i] - '0';

                if (doubleDigit)
                {
                    digit *= 2;

                    if (digit > 9)
                        digit -= 9;
                }

                sum += digit;
                doubleDigit = !doubleDigit;
            }

            return sum % 10 == 0;
        }
    }
}