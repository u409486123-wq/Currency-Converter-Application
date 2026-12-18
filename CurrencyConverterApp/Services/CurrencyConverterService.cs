using System;
using System.Collections.Generic;
using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    /// <summary>
    /// خدمة تحويل العملات وحساب الأسعار التقاطعية.
    /// ترث من BaseRateService وتنفذ الواجهة IConverterService.
    /// </summary>
    public class CurrencyConverterService : BaseRateService, IConverterService
    {
        private readonly IRateRepository _repository;

        public override string ServiceName
        {
            get { return "خدمة تحويل العملات"; }
        }

        public CurrencyConverterService(IRateRepository repository)
        {
            if (repository == null)
            {
                throw new ArgumentNullException("repository");
            }
            _repository = repository;
        }

        public ConversionResult Convert(decimal amount, string fromCurrency, string toCurrency, DateTime date)
        {
            if (amount < 0m)
            {
                throw new ArgumentOutOfRangeException("amount", "المبلغ المطلوب تحويله لا يمكن أن يكون سالباً.");
            }

            string fromCode = ValidateCurrencyCode(fromCurrency, "عملة المصدر");
            string toCode = ValidateCurrencyCode(toCurrency, "عملة الهدف");

            decimal crossRate = GetCrossRate(fromCode, toCode, date);
            decimal converted = RoundAmount(amount * crossRate);

            return new ConversionResult(amount, fromCode, toCode, converted, crossRate, date.Date);
        }

        public decimal GetCrossRate(string fromCurrency, string toCurrency, DateTime date)
        {
            string fromCode = ValidateCurrencyCode(fromCurrency, "عملة المصدر");
            string toCode = ValidateCurrencyCode(toCurrency, "عملة الهدف");

            ExchangeRateFile rateFile = _repository.GetByDate(date);

            decimal fromRate;
            if (!rateFile.Rates.TryGetValue(fromCode, out fromRate))
            {
                throw new KeyNotFoundException(string.Format("العملة {0} غير متوفرة في ملف تاريخ {1:yyyy-MM-dd}.", fromCode, date));
            }

            decimal toRate;
            if (!rateFile.Rates.TryGetValue(toCode, out toRate))
            {
                throw new KeyNotFoundException(string.Format("العملة {0} غير متوفرة في ملف تاريخ {1:yyyy-MM-dd}.", toCode, date));
            }

            if (fromCode == toCode)
            {
                return 1.0000m;
            }

            // حساب السعر التقاطعي باستخدام decimal بدقة عالية
            decimal rawCrossRate = toRate / fromRate;
            return RoundRate(rawCrossRate);
        }

        public IReadOnlyList<CurrencyRate> GetCurrenciesForDate(DateTime date)
        {
            ExchangeRateFile rateFile = _repository.GetByDate(date);
            List<CurrencyRate> list = new List<CurrencyRate>(rateFile.Rates.Count);

            foreach (KeyValuePair<string, decimal> entry in rateFile.Rates)
            {
                list.Add(new CurrencyRate(
                    entry.Key,
                    CurrencyCatalog.GetArabicName(entry.Key),
                    entry.Value));
            }

            return list;
        }
    }
}
