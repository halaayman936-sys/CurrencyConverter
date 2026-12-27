using System;
using System.Collections.Generic;
using System.Linq;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    public class HistoryStats
    {
        public int Count { get; set; }
        public decimal Min { get; set; }
        public decimal Max { get; set; }
        public decimal Average { get; set; }
    }

    public static class HistoryAnalyzer
    {
        public static List<ChartPoint> GetPoints(RatesArchive archive, string code,
                                                 DateTime from, DateTime to)
        {
            var list = new List<ChartPoint>();
            foreach (DateTime date in archive.Dates)
            {
                if (date < from.Date || date > to.Date) continue;
                DailyRates day;
                if (archive.TryGet(date, out day) && day.HasCurrency(code))
                    list.Add(new ChartPoint { Date = date, Rate = day.GetRate(code) });
            }
            return list;
        }

        public static HistoryStats Summarize(List<ChartPoint> points)
        {
            return new HistoryStats
            {
                Count = points.Count,
                Min = points.Min(p => p.Rate),
                Max = points.Max(p => p.Rate),
                Average = points.Average(p => p.Rate)
            };
        }
    }
}