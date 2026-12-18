using System;
using System.Collections.Generic;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Interfaces
{
    /// <summary>
    /// واجهة خدمة التحليل التاريخي وحساب الإحصائيات وسلاسل الرسم البياني.
    /// </summary>
    public interface IAnalyticsService
    {
        List<HistoricalPoint> GetHistoricalSeries(string fromCurrency, string toCurrency, DateTime startDate, DateTime endDate);

        HistoricalStats CalculateStats(IReadOnlyList<HistoricalPoint> points);
    }
}
