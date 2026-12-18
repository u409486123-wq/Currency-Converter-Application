using System;
using System.Collections.Generic;
using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    /// <summary>
    /// خدمة إدارة المفضلة في الذاكرة فقط (In-Memory) طوال الجلسة.
    /// تُمسح تلقائياً عند تسجيل الخروج أو إغلاق البرنامج.
    /// </summary>
    public class InMemoryFavoritesService : BaseRateService, IFavoritesService
    {
        // تركيب البيانات المطلوب: List<CurrencyPair> للمفضلة
        private readonly List<CurrencyPair> _favorites = new List<CurrencyPair>();

        public override string ServiceName
        {
            get { return "خدمة إدارة الأزواج المفضلة"; }
        }

        public IReadOnlyList<CurrencyPair> GetFavorites()
        {
            return _favorites.AsReadOnly();
        }

        public bool AddFavorite(string fromCurrency, string toCurrency, out string message)
        {
            string fromCode = ValidateCurrencyCode(fromCurrency, "عملة المصدر");
            string toCode = ValidateCurrencyCode(toCurrency, "عملة الهدف");

            if (string.Equals(fromCode, toCode, StringComparison.OrdinalIgnoreCase))
            {
                message = "لا يمكن إضافة زوج عملات متطابق إلى المفضلة.";
                return false;
            }

            CurrencyPair pair = new CurrencyPair(fromCode, toCode);
            if (_favorites.Contains(pair))
            {
                message = string.Format("الزوج {0} موجود بالفعل في قائمة المفضلة.", pair.DisplayName);
                return false;
            }

            _favorites.Add(pair);
            message = string.Format("تمت إضافة {0} إلى المفضلة.", pair.DisplayName);
            return true;
        }

        public bool RemoveFavorite(string fromCurrency, string toCurrency)
        {
            if (string.IsNullOrWhiteSpace(fromCurrency) || string.IsNullOrWhiteSpace(toCurrency))
            {
                return false;
            }

            CurrencyPair target = new CurrencyPair(fromCurrency, toCurrency);
            return _favorites.Remove(target);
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
