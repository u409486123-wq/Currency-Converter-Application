using System;

namespace CurrencyConverterApp.Models
{
    /// <summary>
    /// يمثل سعر عملة واحدة مع اسمها العربي ورمزها.
    /// </summary>
    public class CurrencyRate
    {
        // مبدأ التغليف (Encapsulation): حماية البيانات ومنع التعديل العشوائي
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
                throw new ArgumentException("رمز العملة لا يمكن أن يكون فارغاً.");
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
