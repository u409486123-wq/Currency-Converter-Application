using System;
using System.Collections.Generic;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Interfaces
{
    /// <summary>
    /// واجهة مستودع أسعار الصرف المسؤولة عن قراءة ملفات JSON والتحقق منها.
    /// مبدأ التجريد (Abstraction): فصل مصدر البيانات عن منطق العمل والواجهة.
    /// </summary>
    public interface IRateRepository
    {
        string DataDirectoryPath { get; }

        /// <summary>
        /// تحميل جميع ملفات JSON اليومية في أرشيف مرتب زمنياً (SortedList).
        /// </summary>
        SortedList<DateTime, ExchangeRateFile> LoadAllRates(out List<string> warnings);

        SortedList<DateTime, ExchangeRateFile> GetArchive();

        ExchangeRateFile GetLatestFile();

        ExchangeRateFile GetByDate(DateTime date);

        IReadOnlyList<DateTime> GetAvailableDates();
    }
}
