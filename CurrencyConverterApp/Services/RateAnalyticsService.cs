using System;
using System.Collections.Generic;
using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    public class RateAnalyticsService : BaseRateService, IAnalyticsService
    {
        private readonly IRateRepository _repository;

        public override string ServiceName
        {
            get { return "خدمة التحليل التاريخي"; }
        }

        public RateAnalyticsService(IRateRepository repository)
        {
            if (repository == null)
            {
                throw new ArgumentNullException("repository");
            }
            _repository = repository;
        }

        public List<HistoricalPoint> GetCurrencyHistory(string currencyCode, DateTime startDate, DateTime endDate)
        {
            string code = ValidateCurrencyCode(currencyCode, "العملة");

            DateTime start = startDate.Date;
            DateTime end = endDate.Date;
            if (start > end)
            {
                throw new ArgumentException("تاريخ البداية يجب أن يكون أقدم من أو يساوي تاريخ النهاية.");
            }

            List<HistoricalPoint> points = new List<HistoricalPoint>();
            SortedList<DateTime, ExchangeRateFile> archive = _repository.GetArchive();

            foreach (KeyValuePair<DateTime, ExchangeRateFile> item in archive)
            {
                if (item.Key < start || item.Key > end)
                {
                    continue;
                }

                decimal rate;
                if (item.Value.Rates.TryGetValue(code, out rate))
                {
                    points.Add(new HistoricalPoint(item.Key, rate));
                }
            }

            return points;
        }

        public HistoricalStats CalculateStats(IReadOnlyList<HistoricalPoint> points)
        {
            if (points == null || points.Count == 0)
            {
                throw new InvalidOperationException("لا توجد بيانات متاحة في الفترة المحددة.");
            }

            decimal min = points[0].Rate;
            decimal max = points[0].Rate;
            decimal sum = 0m;

            foreach (HistoricalPoint point in points)
            {
                if (point.Rate < min)
                {
                    min = point.Rate;
                }
                if (point.Rate > max)
                {
                    max = point.Rate;
                }
                sum += point.Rate;
            }

            decimal avg = RoundRate(sum / points.Count);
            return new HistoricalStats(points.Count, RoundRate(min), RoundRate(max), avg);
        }
    }
}
