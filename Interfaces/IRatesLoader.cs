using CurrencyConverter.Models;

namespace CurrencyConverter.Interfaces
{
    public interface IRatesLoader
    {
        DailyRates Load(string path);
    }
}