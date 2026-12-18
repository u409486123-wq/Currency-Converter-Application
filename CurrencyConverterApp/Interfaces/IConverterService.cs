using System;
using System.Collections.Generic;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Interfaces
{
    public interface IConverterService
    {
        ConversionResult Convert(decimal amount, string fromCurrency, string toCurrency, DateTime date);
        decimal GetUnitRate(string fromCurrency, string toCurrency, DateTime date);
        IReadOnlyList<CurrencyRate> GetCurrenciesForDate(DateTime date);
    }
}
