using System;

namespace CurrencyConverterApp.Models
{
    public class CurrencyRate
    {
        public string Code { get; private set; }
        public string ArabicName { get; private set; }
        public decimal Rate { get; private set; }

        public string DisplayText
        {
            get { return string.Format("{0} - {1}", Code, ArabicName); }
        }

        public CurrencyRate(string code, string arabicName, decimal rate)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                throw new ArgumentException("رمز العملة مطلوب.");
            }
            if (rate <= 0m)
            {
                throw new ArgumentException("سعر الصرف يجب أن يكون أكبر من صفر.");
            }

            Code = code.Trim().ToUpperInvariant();
            ArabicName = string.IsNullOrWhiteSpace(arabicName) ? Code : arabicName.Trim();
            Rate = rate;
        }
    }
}
