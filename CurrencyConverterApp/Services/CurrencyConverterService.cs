using System;
using System.Collections.Generic;
using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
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
                throw new ArgumentOutOfRangeException("amount", "المبلغ يجب أن يكون صفراً أو أكبر.");
            }

            string fromCode = ValidateCurrencyCode(fromCurrency, "عملة المصدر");
            string toCode = ValidateCurrencyCode(toCurrency, "عملة الهدف");

            ExchangeRateFile rateFile = _repository.GetByDate(date);
            decimal fromRate = GetRateFromFile(rateFile, fromCode, date);
            decimal toRate = GetRateFromFile(rateFile, toCode, date);

            decimal unitRate = fromCode == toCode ? 1.0000m : RoundRate(toRate / fromRate);
            decimal converted = fromCode == toCode
                ? RoundRate(amount)
                : RoundRate(amount * (toRate / fromRate));

            return new ConversionResult(amount, fromCode, toCode, converted, unitRate, date.Date);
        }

        public decimal GetUnitRate(string fromCurrency, string toCurrency, DateTime date)
        {
            string fromCode = ValidateCurrencyCode(fromCurrency, "عملة المصدر");
            string toCode = ValidateCurrencyCode(toCurrency, "عملة الهدف");

            if (fromCode == toCode)
            {
                return 1.0000m;
            }

            ExchangeRateFile rateFile = _repository.GetByDate(date);
            decimal fromRate = GetRateFromFile(rateFile, fromCode, date);
            decimal toRate = GetRateFromFile(rateFile, toCode, date);

            return RoundRate(toRate / fromRate);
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

        private decimal GetRateFromFile(ExchangeRateFile rateFile, string code, DateTime date)
        {
            decimal rate;
            if (!rateFile.Rates.TryGetValue(code, out rate))
            {
                throw new KeyNotFoundException(string.Format("العملة {0} غير متوفرة في تاريخ {1:dd-MM-yyyy}.", code, date));
            }
            return rate;
        }
    }
}
