using System;
using System.Collections.Generic;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Interfaces
{
    public interface IRateRepository
    {
        string DataDirectoryPath { get; }
        SortedList<DateTime, ExchangeRateFile> LoadAllRates(out List<string> errors);
        int ImportFiles(string[] filePaths, out List<string> errors);
        SortedList<DateTime, ExchangeRateFile> GetArchive();
        ExchangeRateFile GetLatestFile();
        ExchangeRateFile GetByDate(DateTime date);
        IReadOnlyList<DateTime> GetAvailableDates();
    }
}
