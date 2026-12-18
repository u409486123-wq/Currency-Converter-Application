using System;
using System.Collections.Generic;
using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    /// <summary>
    /// خدمة التحليل التاريخي وحساب الإحصائيات وسلاسل الرسم البياني.
    /// </summary>
    public class RateAnalyticsService : BaseRateService, IAnalyticsService
    {
        private readonly IRateRepository _repository;

        public override string ServiceName
        {
            get { return "خدمة التحليل التاريخي لأسعار الصرف"; }
        }

        public RateAnalyticsService(IRateRepository repository)
        {
            if (repository == null)
            {
                throw new ArgumentNullException("repository");
            }
            _repository = repository;
        }

        public List<HistoricalPoint> GetHistoricalSeries(
            string fromCurrency,
            string toCurrency,
            DateTime startDate,
            DateTime endDate)
        {
            string fromCode = ValidateCurrencyCode(fromCurrency, "عملة المصدر");
            string toCode = ValidateCurrencyCode(toCurrency, "عملة الهدف");

            DateTime start = startDate.Date;
            DateTime end = endDate.Date;
            if (start > end)
            {
                throw new ArgumentException("تاريخ البداية يجب أن يكون أقدم من أو يساوي تاريخ النهاية.");
            }

            // تركيب البيانات المطلوب: List<HistoricalPoint> لبيانات الجدول والرسم البياني
            List<HistoricalPoint> series = new List<HistoricalPoint>();
            SortedList<DateTime, ExchangeRateFile> archive = _repository.GetArchive();

            decimal? previousRate = null;

            foreach (KeyValuePair<DateTime, ExchangeRateFile> item in archive)
            {
                if (item.Key < start || item.Key > end)
                {
                    continue;
                }

                ExchangeRateFile file = item.Value;
                decimal fromRate;
                decimal toRate;
                if (!file.Rates.TryGetValue(fromCode, out fromRate) ||
                    !file.Rates.TryGetValue(toCode, out toRate))
                {
                    continue;
                }

                decimal rate = fromCode == toCode
                    ? 1.0000m
                    : RoundRate(toRate / fromRate);

                decimal? dailyChangePercent = null;
                if (previousRate.HasValue && previousRate.Value > 0m)
                {
                    dailyChangePercent = Math.Round(
                        ((rate - previousRate.Value) / previousRate.Value) * 100m,
                        2,
                        MidpointRounding.AwayFromZero);
                }

                series.Add(new HistoricalPoint(item.Key, rate, dailyChangePercent));
                previousRate = rate;
            }

            return series;
        }

        public HistoricalStats CalculateStats(IReadOnlyList<HistoricalPoint> points)
        {
            if (points == null || points.Count == 0)
            {
                throw new InvalidOperationException("لا توجد نقاط بيانات تاريخية كافية لحساب الإحصائيات.");
            }

            HistoricalPoint minPoint = points[0];
            HistoricalPoint maxPoint = points[0];
            decimal sum = 0m;

            foreach (HistoricalPoint point in points)
            {
                if (point.Rate < minPoint.Rate)
                {
                    minPoint = point;
                }
                if (point.Rate > maxPoint.Rate)
                {
                    maxPoint = point;
                }
                sum += point.Rate;
            }

            decimal average = RoundRate(sum / points.Count);
            decimal startRate = points[0].Rate;
            decimal endRate = points[points.Count - 1].Rate;
            decimal changeAmount = RoundRate(endRate - startRate);
            decimal changePercent = startRate > 0m
                ? Math.Round((changeAmount / startRate) * 100m, 2, MidpointRounding.AwayFromZero)
                : 0m;

            return new HistoricalStats(
                minPoint.Rate,
                minPoint.Date,
                maxPoint.Rate,
                maxPoint.Date,
                average,
                startRate,
                endRate,
                changeAmount,
                changePercent,
                points.Count);
        }
    }
}
