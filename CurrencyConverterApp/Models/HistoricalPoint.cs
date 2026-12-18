using System;

namespace CurrencyConverterApp.Models
{
    public class HistoricalPoint
    {
        public DateTime Date { get; private set; }
        public decimal Rate { get; private set; }

        public HistoricalPoint(DateTime date, decimal rate)
        {
            if (rate <= 0m)
            {
                throw new ArgumentException("السعر يجب أن يكون أكبر من صفر.");
            }

            Date = date.Date;
            Rate = rate;
        }
    }
}
