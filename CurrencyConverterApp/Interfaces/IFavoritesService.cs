using System.Collections.Generic;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Interfaces
{
    /// <summary>
    /// واجهة إدارة أزواج العملات المفضلة في الذاكرة (In-Memory) طوال الجلسة.
    /// </summary>
    public interface IFavoritesService
    {
        IReadOnlyList<CurrencyPair> GetFavorites();

        bool AddFavorite(string fromCurrency, string toCurrency, out string message);

        bool RemoveFavorite(string fromCurrency, string toCurrency);

        bool Contains(string fromCurrency, string toCurrency);

        void Clear();
    }
}
