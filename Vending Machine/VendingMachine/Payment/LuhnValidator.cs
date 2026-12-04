using System;
using System.Collections.Generic;
using System.Text;

namespace iQuest.VendingMachine.Payment
{
    internal static class LuhnValidator
    {
        public static bool IsValid(string cardNumber)
        {
            if (string.IsNullOrWhiteSpace(cardNumber))
                return false;

            int sum = 0;
            bool doubleDigit = false;

            for (int i = cardNumber.Length - 1; i >= 0; i--)
            {
                if (cardNumber[i] < '0' || cardNumber[i] > '9')
                    return false;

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
