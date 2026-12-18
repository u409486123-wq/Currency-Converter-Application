using System;

namespace CurrencyConverterApp.Models
{
    public class CurrencyPair
    {
        public string FromCurrency { get; private set; }
        public string ToCurrency { get; private set; }

        public CurrencyPair(string fromCurrency, string toCurrency)
        {
            if (string.IsNullOrWhiteSpace(fromCurrency) || string.IsNullOrWhiteSpace(toCurrency))
            {
                throw new ArgumentException("يرجى تحديد عملة المصدر وعملة الهدف.");
            }

            FromCurrency = fromCurrency.Trim().ToUpperInvariant();
            ToCurrency = toCurrency.Trim().ToUpperInvariant();
        }

        public override bool Equals(object obj)
        {
            CurrencyPair other = obj as CurrencyPair;
            if (other == null)
            {
                return false;
            }

            return string.Equals(FromCurrency, other.FromCurrency, StringComparison.OrdinalIgnoreCase)
                && string.Equals(ToCurrency, other.ToCurrency, StringComparison.OrdinalIgnoreCase);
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
    }
}
