using System;
using System.Collections.Generic;
using System.IO;
using System.Security;
using CurrencyConverter.Interfaces;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    public class RatesArchive : IRatesProvider
    {
        private readonly SortedList<DateTime, DailyRates> _days =
            new SortedList<DateTime, DailyRates>();

        public int Count
        {
            get { return _days.Count; }
        }

        public IList<DateTime> Dates
        {
            get { return _days.Keys; }
        }

        public DailyRates Latest
        {
            get
            {
                return _days.Count == 0
                    ? null
                    : _days.Values[_days.Count - 1];
            }
        }

        public void Add(DailyRates day)
        {
            if (day == null)
                throw new ArgumentNullException(nameof(day));

            _days[day.Date.Date] = day;
        }

        public bool TryGet(DateTime date, out DailyRates day)
        {
            return _days.TryGetValue(date.Date, out day);
        }

        public List<string> LoadFiles(
            IRatesLoader loader,
            IEnumerable<string> paths)
        {
            if (loader == null)
                throw new ArgumentNullException(nameof(loader));

            if (paths == null)
                throw new ArgumentNullException(nameof(paths));

            var errors = new List<string>();

            foreach (var p in paths)
            {
                if (string.IsNullOrWhiteSpace(p))
                {
                    errors.Add("مسار الملف فارغ أو غير صالح.");
                    continue;
                }

                try
                {
                    Add(loader.Load(p));
                }
                catch (Exception ex) when (
                    ex is FormatException ||
                    ex is IOException ||
                    ex is UnauthorizedAccessException ||
                    ex is ArgumentException ||
                    ex is NotSupportedException ||
                    ex is SecurityException)
                {
                    errors.Add(
                        Path.GetFileName(p) + ": " + ex.Message);
                }
            }

            return errors;
        }
    }
}