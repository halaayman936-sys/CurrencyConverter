using System;
using System.Collections.Generic;
using CurrencyConverter.Models;

namespace CurrencyConverter.Interfaces
{
    public interface IRatesProvider
    {
        int Count { get; }
        IList<DateTime> Dates { get; }
        DailyRates Latest { get; }
        bool TryGet(DateTime date, out DailyRates day);
    }
}