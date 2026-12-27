using System;
using System.Collections.Generic;

namespace CurrencyConverter.Models
{
    public class DailyRates
    {
        private readonly Dictionary<string, decimal> _rates;

        public DateTime Date { get; private set; }
        public string Base { get; private set; }
        public IReadOnlyDictionary<string, decimal> Rates { get { return _rates; } }

        public DailyRates(DateTime date, string baseCurrency,
                          Dictionary<string, decimal> rates)
        {
            Date = date;
            Base = baseCurrency;
            _rates = rates;
        }

        public bool HasCurrency(string code) { return _rates.ContainsKey(code); }
        public decimal GetRate(string code) { return _rates[code]; }
    }
}