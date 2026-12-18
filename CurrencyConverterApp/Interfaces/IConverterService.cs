using System;
using System.Collections.Generic;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Interfaces
{
    /// <summary>
    /// واجهة خدمة تحويل العملات وحساب الأسعار التقاطعية باستخدام decimal.
    /// </summary>
    public interface IConverterService
    {
        ConversionResult Convert(decimal amount, string fromCurrency, string toCurrency, DateTime date);

        decimal GetCrossRate(string fromCurrency, string toCurrency, DateTime date);

        IReadOnlyList<CurrencyRate> GetCurrenciesForDate(DateTime date);
    }
}
