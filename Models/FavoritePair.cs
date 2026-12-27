using System;

namespace CurrencyConverter.Models
{
    public class FavoritePair : Tuple<string, string>
    {
        public FavoritePair(string from, string to)
            : base(from, to)
        {
        }

        public string From
        {
            get { return Item1; }
        }

        public string To
        {
            get { return Item2; }
        }

        public override string ToString()
        {
            return From + " > " + To;
        }
    }
}