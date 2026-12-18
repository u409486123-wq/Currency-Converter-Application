using System;

namespace CurrencyConverterApp.Models
{
    /// <summary>
    /// يمثل الملخص الإحصائي لسلسلة أسعار الصرف التاريخية.
    /// </summary>
    public class HistoricalStats
    {
        public decimal MinRate { get; private set; }
        public DateTime MinDate { get; private set; }
        public decimal MaxRate { get; private set; }
        public DateTime MaxDate { get; private set; }
        public decimal AverageRate { get; private set; }
        public decimal StartRate { get; private set; }
        public decimal EndRate { get; private set; }
        public decimal ChangeAmount { get; private set; }
        public decimal ChangePercent { get; private set; }
        public int PointsCount { get; private set; }

        public HistoricalStats(
            decimal minRate,
            DateTime minDate,
            decimal maxRate,
            DateTime maxDate,
            decimal averageRate,
            decimal startRate,
            decimal endRate,
            decimal changeAmount,
            decimal changePercent,
            int pointsCount)
        {
            MinRate = minRate;
            MinDate = minDate;
            MaxRate = maxRate;
            MaxDate = maxDate;
            AverageRate = averageRate;
            StartRate = startRate;
            EndRate = endRate;
            ChangeAmount = changeAmount;
            ChangePercent = changePercent;
            PointsCount = pointsCount;
        }
    }
}
