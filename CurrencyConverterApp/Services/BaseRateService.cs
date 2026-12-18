using System;

namespace CurrencyConverterApp.Services
{
    public abstract class BaseRateService
    {
        public virtual string ServiceName
        {
            get { return "خدمة أسعار الصرف"; }
        }

        protected string ValidateCurrencyCode(string code, string fieldLabel)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                throw new ArgumentException(string.Format("يرجى تحديد {0}.", fieldLabel));
            }

            return code.Trim().ToUpperInvariant();
        }

        protected virtual decimal RoundRate(decimal rate)
        {
            return Math.Round(rate, 4, MidpointRounding.AwayFromZero);
        }
    }
}
