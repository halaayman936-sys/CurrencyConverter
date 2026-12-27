using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using CurrencyConverter.Interfaces;

namespace CurrencyConverter.Services
{
    public static class AppState
    {
        private static bool _loaded;

        public static RatesArchive Archive { get; private set; } = new RatesArchive();
        public static IRatesLoader Loader { get; private set; } = new JsonRatesLoader();
        public static FavoritesService Favorites { get; private set; } = new FavoritesService();

        public static List<string> EnsureLoaded()
        {
            var errors = new List<string>();
            if (_loaded) return errors;
            _loaded = true;

            string folder = Path.Combine(Application.StartupPath, "Data");
            if (!Directory.Exists(folder))
            {
                errors.Add("مجلد Data غير موجود.");
                return errors;
            }

            string[] files = Directory.GetFiles(folder, "*.json");
            if (files.Length == 0)
                errors.Add("لا توجد ملفات JSON في مجلد Data.");
            else
                errors.AddRange(Archive.LoadFiles(Loader, files));

            return errors;
        }
    }
}