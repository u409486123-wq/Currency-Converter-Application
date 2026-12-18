using System;
using System.Collections.Generic;

namespace CurrencyConverterApp.Models
{
    /// <summary>
    /// يمثل ملف أسعار الصرف ليوم واحد (يُقرأ من ملف JSON).
    /// يرث من BaseCurrencyRecord (مبدأ الوراثة Inheritance).
    /// </summary>
    public class ExchangeRateFile : BaseCurrencyRecord
    {
        // مبدأ التغليف (Encapsulation): خصائص للقراءة فقط من الخارج (private set)
        public string BaseCurrency { get; private set; }
        public string FileName { get; private set; }

        // تركيب البيانات المطلوب: Dictionary<string, decimal> لأسعار العملات اليومية
        public Dictionary<string, decimal> Rates { get; private set; }

        public ExchangeRateFile(DateTime date, string baseCurrency, Dictionary<string, decimal> rates, string fileName)
            : base(date)
        {
            if (string.IsNullOrWhiteSpace(baseCurrency))
            {
                throw new ArgumentException("العملة الأساسية (base) مطلوبة ولا يمكن أن تكون فارغة.");
            }

            BaseCurrency = baseCurrency.Trim().ToUpperInvariant();
            FileName = string.IsNullOrWhiteSpace(fileName) ? string.Format("{0:yyyy-MM-dd}.json", date) : fileName;
            Rates = rates != null
                ? new Dictionary<string, decimal>(rates, StringComparer.OrdinalIgnoreCase)
                : new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
        }

        // مبدأ تعدد الأشكال (Polymorphism): إعادة تعريف دالة التحقق من صحة البيانات
        public override bool IsValid(out string errorMessage)
        {
            if (!base.IsValid(out errorMessage))
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(BaseCurrency))
            {
                errorMessage = string.Format("الملف {0}: العملة الأساسية مفقودة.", FileName);
                return false;
            }

            if (Rates == null || Rates.Count == 0)
            {
                errorMessage = string.Format("الملف {0}: قائمة أسعار الصرف فارغة.", FileName);
                return false;
            }

            decimal baseRate;
            if (!Rates.TryGetValue(BaseCurrency, out baseRate) || baseRate <= 0m)
            {
                errorMessage = string.Format("الملف {0}: يجب أن يحتوي على سعر صالح للعملة الأساسية ({1}).", FileName, BaseCurrency);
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

        // مبدأ تعدد الأشكال (Polymorphism): تنفيذ الدالة المجردة من الصنف الأب
        public override string GetSummary()
        {
            return string.Format("تاريخ {0:yyyy-MM-dd} | العملة الأساسية: {1} | عدد العملات: {2}", Date, BaseCurrency, Rates.Count);
        }
    }
}
