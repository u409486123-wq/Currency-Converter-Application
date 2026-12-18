using System;
using System.Collections.Generic;

namespace CurrencyConverterApp.Models
{
    public class ExchangeRateFile : BaseCurrencyRecord
    {
        public string BaseCurrency { get; private set; }
        public string FileName { get; private set; }
        public Dictionary<string, decimal> Rates { get; private set; }

        public ExchangeRateFile(DateTime date, string baseCurrency, Dictionary<string, decimal> rates, string fileName)
            : base(date)
        {
            BaseCurrency = string.IsNullOrWhiteSpace(baseCurrency)
                ? string.Empty
                : baseCurrency.Trim().ToUpperInvariant();

            FileName = string.IsNullOrWhiteSpace(fileName)
                ? string.Format("{0:yyyy-MM-dd}.json", date)
                : fileName;

            Rates = rates != null
                ? new Dictionary<string, decimal>(rates, StringComparer.OrdinalIgnoreCase)
                : new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
        }

        public override bool IsValid(out string errorMessage)
        {
            if (!base.IsValid(out errorMessage))
            {
                return false;
            }

            if (!string.Equals(BaseCurrency, "USD", StringComparison.OrdinalIgnoreCase))
            {
                errorMessage = string.Format("الملف {0}: يجب أن تكون العملة الأساسية USD.", FileName);
                return false;
            }

            if (Rates == null || Rates.Count == 0)
            {
                errorMessage = string.Format("الملف {0}: قائمة الأسعار فارغة.", FileName);
                return false;
            }

            decimal usdRate;
            if (!Rates.TryGetValue("USD", out usdRate) || usdRate != 1.0m)
            {
                errorMessage = string.Format("الملف {0}: يجب أن تكون قيمة USD مساوية لـ 1.0.", FileName);
                return false;
            }

            foreach (KeyValuePair<string, decimal> entry in Rates)
            {
                if (string.IsNullOrWhiteSpace(entry.Key))
                {
                    errorMessage = string.Format("الملف {0}: يوجد رمز عملة فارغ.", FileName);
                    return false;
                }

                if (entry.Value <= 0m)
                {
                    errorMessage = string.Format("الملف {0}: سعر العملة {1} يجب أن يكون أكبر من صفر.", FileName, entry.Key);
                    return false;
                }
            }

            errorMessage = string.Empty;
            return true;
        }

        public override string GetSummary()
        {
            return string.Format("{0:dd-MM-yyyy} ({1} عملة)", Date, Rates.Count);
        }
    }
}
