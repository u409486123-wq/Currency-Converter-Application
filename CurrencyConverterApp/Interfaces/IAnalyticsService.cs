using System;
using System.Collections.Generic;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Interfaces
{
    public interface IAnalyticsService
    {
        List<HistoricalPoint> GetCurrencyHistory(string currencyCode, DateTime startDate, DateTime endDate);
        HistoricalStats CalculateStats(IReadOnlyList<HistoricalPoint> points);
    }
}
