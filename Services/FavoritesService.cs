using System.Collections.Generic;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    public class FavoritesService
    {
        private readonly List<FavoritePair> _items = new List<FavoritePair>();

        public IReadOnlyList<FavoritePair> Items { get { return _items; } }

        public bool Add(string from, string to)
        {
            var pair = new FavoritePair(from, to);
            if (_items.Contains(pair)) return false;
            _items.Add(pair);
            return true;
        }

        public void Remove(FavoritePair pair) { _items.Remove(pair); }
        public void Clear() { _items.Clear(); }
    }
}