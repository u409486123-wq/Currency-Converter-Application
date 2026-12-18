using System;
using System.Collections.Generic;
using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    public class InMemoryFavoritesService : BaseRateService, IFavoritesService
    {
        private readonly List<CurrencyPair> _favorites = new List<CurrencyPair>();

        public override string ServiceName
        {
            get { return "خدمة المفضلة"; }
        }

        public IReadOnlyList<CurrencyPair> GetFavorites()
        {
            return _favorites.AsReadOnly();
        }

        public bool AddFavorite(string fromCurrency, string toCurrency, out string message)
        {
            string fromCode = ValidateCurrencyCode(fromCurrency, "عملة المصدر");
            string toCode = ValidateCurrencyCode(toCurrency, "عملة الهدف");

            CurrencyPair pair = new CurrencyPair(fromCode, toCode);
            if (_favorites.Contains(pair))
            {
                message = string.Format("الزوج {0} -> {1} موجود بالفعل في المفضلة.", fromCode, toCode);
                return false;
            }

            _favorites.Add(pair);
            message = string.Format("تمت إضافة {0} -> {1} إلى المفضلة.", fromCode, toCode);
            return true;
        }

        public bool RemoveFavorite(string fromCurrency, string toCurrency)
        {
            if (string.IsNullOrWhiteSpace(fromCurrency) || string.IsNullOrWhiteSpace(toCurrency))
            {
                return false;
            }

            return _favorites.Remove(new CurrencyPair(fromCurrency, toCurrency));
        }

        public bool Contains(string fromCurrency, string toCurrency)
        {
            if (string.IsNullOrWhiteSpace(fromCurrency) || string.IsNullOrWhiteSpace(toCurrency))
            {
                return false;
            }

            return _favorites.Contains(new CurrencyPair(fromCurrency, toCurrency));
        }

        public void Clear()
        {
            _favorites.Clear();
        }
    }
}
