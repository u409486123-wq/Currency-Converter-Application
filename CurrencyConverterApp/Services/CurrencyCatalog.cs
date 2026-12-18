using System;
using System.Collections.Generic;

namespace CurrencyConverterApp.Services
{
    /// <summary>
    /// دليل أسماء العملات باللغة العربية لسهولة العرض في القوائم والجداول.
    /// </summary>
    public static class CurrencyCatalog
    {
        private static readonly Dictionary<string, string> ArabicNames =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "USD", "الدولار الأمريكي" },
                { "ILS", "الشيكل الجديد" },
                { "JOD", "الدينار الأردني" },
                { "EGP", "الجنيه المصري" },
                { "SAR", "الريال السعودي" },
                { "AED", "الدرهم الإماراتي" },
                { "KWD", "الدينار الكويتي" },
                { "QAR", "الريال القطري" },
                { "BHD", "الدينار البحريني" },
                { "OMR", "الريال العماني" },
                { "TRY", "الليرة التركية" },
                { "EUR", "اليورو الأوروبي" },
                { "GBP", "الجنيه الإسترليني" }
            };

        public static string GetArabicName(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return string.Empty;
            }

            string name;
            if (ArabicNames.TryGetValue(code.Trim(), out name))
            {
                return name;
            }

            return code.Trim().ToUpperInvariant();
        }
    }
}
