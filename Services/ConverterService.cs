using System;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    public class ConverterService
    {
        public decimal Convert(decimal amount, decimal rateFrom, decimal rateTo)
        {
            if (rateFrom <= 0 || rateTo <= 0)
                throw new ArgumentException("سعر الصرف غير صالح.");
            return amount * (rateTo / rateFrom);
        }

        public decimal Convert(DailyRates day, string from, string to, decimal amount)
        {
            return Convert(amount, day.GetRate(from), day.GetRate(to));
        }
    }
}