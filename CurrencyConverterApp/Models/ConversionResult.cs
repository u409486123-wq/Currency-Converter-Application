using System;

namespace CurrencyConverterApp.Models
{
    /// <summary>
    /// يمثل نتيجة عملية تحويل عملة باستخدام النوع decimal.
    /// </summary>
    public class ConversionResult
    {
        public decimal Amount { get; private set; }
        public string FromCurrency { get; private set; }
        public string ToCurrency { get; private set; }
        public decimal ConvertedAmount { get; private set; }
        public decimal EffectiveRate { get; private set; }
        public DateTime RateDate { get; private set; }

        public ConversionResult(
            decimal amount,
            string fromCurrency,
            string toCurrency,
            decimal convertedAmount,
            decimal effectiveRate,
            DateTime rateDate)
        {
            Amount = amount;
            FromCurrency = fromCurrency;
            ToCurrency = toCurrency;
            ConvertedAmount = convertedAmount;
            EffectiveRate = effectiveRate;
            RateDate = rateDate;
        }
    }
}
