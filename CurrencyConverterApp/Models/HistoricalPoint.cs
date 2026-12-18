using System;

namespace CurrencyConverterApp.Models
{
    /// <summary>
    /// يمثل نقطة بيانات تاريخية واحدة للجدول والرسم البياني.
    /// </summary>
    public class HistoricalPoint
    {
        public DateTime Date { get; private set; }
        public decimal Rate { get; private set; }
        public decimal? DailyChangePercent { get; private set; }

        public string FormattedDate
        {
            get { return Date.ToString("yyyy-MM-dd"); }
        }

        public HistoricalPoint(DateTime date, decimal rate, decimal? dailyChangePercent)
        {
            if (rate <= 0m)
            {
                throw new ArgumentException("سعر الصرف التاريخي يجب أن يكون أكبر من صفر.");
            }

            Date = date.Date;
            Rate = rate;
            DailyChangePercent = dailyChangePercent;
        }
    }
}
