using System;

namespace CurrencyConverterApp.Models
{
    /// <summary>
    /// يمثل زوج عملات مفضل يُخزن في الذاكرة خلال الجلسة فقط.
    /// </summary>
    public class CurrencyPair
    {
        // مبدأ التغليف (Encapsulation): خصائص بـ private set
        public string FromCurrency { get; private set; }
        public string ToCurrency { get; private set; }
        public DateTime AddedAt { get; private set; }

        public string DisplayName
        {
            get { return string.Format("{0}  ◄──  {1}", FromCurrency, ToCurrency); }
        }

        public CurrencyPair(string fromCurrency, string toCurrency)
        {
            if (string.IsNullOrWhiteSpace(fromCurrency) || string.IsNullOrWhiteSpace(toCurrency))
            {
                throw new ArgumentException("يجب تحديد عملة المصدر وعملة الهدف.");
            }

            FromCurrency = fromCurrency.Trim().ToUpperInvariant();
            ToCurrency = toCurrency.Trim().ToUpperInvariant();
            AddedAt = DateTime.Now;
        }

        // مبدأ تعدد الأشكال (Polymorphism): إعادة تعريف Equals و GetHashCode للمقارنة المنطقية للأزواج
        public override bool Equals(object obj)
        {
            CurrencyPair other = obj as CurrencyPair;
            if (other != null)
            {
                return string.Equals(FromCurrency, other.FromCurrency, StringComparison.OrdinalIgnoreCase)
                    && string.Equals(ToCurrency, other.ToCurrency, StringComparison.OrdinalIgnoreCase);
            }
            return false;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + StringComparer.OrdinalIgnoreCase.GetHashCode(FromCurrency);
                hash = hash * 23 + StringComparer.OrdinalIgnoreCase.GetHashCode(ToCurrency);
                return hash;
            }
        }

        public override string ToString()
        {
            return DisplayName;
        }
    }
}
