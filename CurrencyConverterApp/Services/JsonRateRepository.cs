using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Web.Script.Serialization;
using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    public class JsonRateRepository : BaseRateService, IRateRepository
    {
        private SortedList<DateTime, ExchangeRateFile> _archive;

        public override string ServiceName
        {
            get { return "مستودع ملفات JSON"; }
        }

        public string DataDirectoryPath { get; private set; }

        public JsonRateRepository(string dataDirectoryPath = null)
        {
            DataDirectoryPath = string.IsNullOrWhiteSpace(dataDirectoryPath)
                ? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data")
                : dataDirectoryPath;

            _archive = new SortedList<DateTime, ExchangeRateFile>();
        }

        public SortedList<DateTime, ExchangeRateFile> LoadAllRates(out List<string> errors)
        {
            errors = new List<string>();
            SortedList<DateTime, ExchangeRateFile> loaded = new SortedList<DateTime, ExchangeRateFile>();

            if (!Directory.Exists(DataDirectoryPath))
            {
                errors.Add("مجلد البيانات غير موجود.");
                _archive = loaded;
                return _archive;
            }

            string[] jsonFiles = Directory.GetFiles(DataDirectoryPath, "*.json", SearchOption.TopDirectoryOnly);
            if (jsonFiles.Length == 0)
            {
                errors.Add("لا توجد ملفات JSON في مجلد البيانات.");
                _archive = loaded;
                return _archive;
            }

            foreach (string filePath in jsonFiles)
            {
                ExchangeRateFile rateFile;
                string error;
                if (!TryParseFile(filePath, out rateFile, out error))
                {
                    errors.Add(error);
                    continue;
                }

                if (loaded.ContainsKey(rateFile.Date))
                {
                    errors.Add(string.Format("الملف {0}: يوجد ملف آخر لنفس التاريخ ({1:yyyy-MM-dd}).", rateFile.FileName, rateFile.Date));
                    continue;
                }

                loaded.Add(rateFile.Date, rateFile);
            }

            _archive = loaded;
            return _archive;
        }

        public int ImportFiles(string[] filePaths, out List<string> errors)
        {
            errors = new List<string>();
            if (filePaths == null || filePaths.Length == 0)
            {
                return 0;
            }

            if (!Directory.Exists(DataDirectoryPath))
            {
                Directory.CreateDirectory(DataDirectoryPath);
            }

            int importedCount = 0;
            foreach (string sourcePath in filePaths)
            {
                ExchangeRateFile rateFile;
                string error;
                if (!TryParseFile(sourcePath, out rateFile, out error))
                {
                    errors.Add(error);
                    continue;
                }

                string targetName = string.Format("{0:yyyy-MM-dd}.json", rateFile.Date);
                string targetPath = Path.Combine(DataDirectoryPath, targetName);
                File.Copy(sourcePath, targetPath, true);

                _archive[rateFile.Date] = new ExchangeRateFile(
                    rateFile.Date,
                    rateFile.BaseCurrency,
                    rateFile.Rates,
                    targetName);

                importedCount++;
            }

            return importedCount;
        }

        public SortedList<DateTime, ExchangeRateFile> GetArchive()
        {
            return _archive;
        }

        public ExchangeRateFile GetLatestFile()
        {
            if (_archive == null || _archive.Count == 0)
            {
                throw new InvalidOperationException("لا توجد بيانات أسعار صرف محملة.");
            }

            return _archive.Values[_archive.Count - 1];
        }

        public ExchangeRateFile GetByDate(DateTime date)
        {
            DateTime key = date.Date;
            ExchangeRateFile file;
            if (_archive == null || !_archive.TryGetValue(key, out file))
            {
                throw new KeyNotFoundException(string.Format("لا توجد بيانات للتاريخ {0:dd-MM-yyyy}.", key));
            }

            return file;
        }

        public IReadOnlyList<DateTime> GetAvailableDates()
        {
            List<DateTime> dates = new List<DateTime>(_archive.Count);
            foreach (DateTime date in _archive.Keys)
            {
                dates.Add(date);
            }
            return dates;
        }

        private bool TryParseFile(string filePath, out ExchangeRateFile rateFile, out string error)
        {
            rateFile = null;
            string fileName = Path.GetFileName(filePath);

            try
            {
                string rawJson = File.ReadAllText(filePath);
                if (string.IsNullOrWhiteSpace(rawJson))
                {
                    error = string.Format("الملف {0}: فارغ.", fileName);
                    return false;
                }

                JavaScriptSerializer serializer = new JavaScriptSerializer();
                Dictionary<string, object> root = serializer.Deserialize<Dictionary<string, object>>(rawJson);
                if (root == null)
                {
                    error = string.Format("الملف {0}: صيغة JSON غير صالحة.", fileName);
                    return false;
                }

                DateTime parsedDate;
                if (!TryParseDate(root, fileName, out parsedDate, out error))
                {
                    return false;
                }

                object baseObj;
                if (!root.TryGetValue("base", out baseObj) || baseObj == null)
                {
                    error = string.Format("الملف {0}: حقل العملة الأساسية (base) مفقود.", fileName);
                    return false;
                }

                string baseCurrency = baseObj.ToString().Trim().ToUpperInvariant();

                Dictionary<string, decimal> rates;
                if (!TryParseRates(root, fileName, out rates, out error))
                {
                    return false;
                }

                ExchangeRateFile candidate = new ExchangeRateFile(parsedDate, baseCurrency, rates, fileName);
                if (!candidate.IsValid(out error))
                {
                    return false;
                }

                rateFile = candidate;
                error = string.Empty;
                return true;
            }
            catch (Exception ex)
            {
                error = string.Format("الملف {0}: تعذر قراءة الملف ({1}).", fileName, ex.Message);
                return false;
            }
        }

        private bool TryParseDate(Dictionary<string, object> root, string fileName, out DateTime parsedDate, out string error)
        {
            parsedDate = DateTime.MinValue;
            object dateObj;
            if (!root.TryGetValue("date", out dateObj) || dateObj == null)
            {
                error = string.Format("الملف {0}: حقل التاريخ (date) مفقود.", fileName);
                return false;
            }

            string dateText = dateObj.ToString().Trim();
            if (!DateTime.TryParseExact(
                    dateText,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out parsedDate))
            {
                error = string.Format("الملف {0}: صيغة التاريخ '{1}' غير صالحة (المطلوب yyyy-MM-dd).", fileName, dateText);
                return false;
            }

            error = string.Empty;
            return true;
        }

        private bool TryParseRates(Dictionary<string, object> root, string fileName, out Dictionary<string, decimal> rates, out string error)
        {
            rates = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            object ratesObj;
            if (!root.TryGetValue("rates", out ratesObj) || !(ratesObj is IDictionary))
            {
                error = string.Format("الملف {0}: حقل الأسعار (rates) غير صالح.", fileName);
                return false;
            }

            IDictionary rawRates = (IDictionary)ratesObj;
            foreach (DictionaryEntry entry in rawRates)
            {
                string code = entry.Key != null ? entry.Key.ToString().Trim().ToUpperInvariant() : string.Empty;
                if (string.IsNullOrWhiteSpace(code))
                {
                    error = string.Format("الملف {0}: رمز عملة فارغ.", fileName);
                    return false;
                }

                if (entry.Value == null)
                {
                    error = string.Format("الملف {0}: قيمة العملة {1} فارغة.", fileName, code);
                    return false;
                }

                string rawValue = Convert.ToString(entry.Value, CultureInfo.InvariantCulture);
                decimal rateValue;
                if (!decimal.TryParse(rawValue, NumberStyles.Any, CultureInfo.InvariantCulture, out rateValue))
                {
                    error = string.Format("الملف {0}: قيمة غير رقمية للعملة {1}.", fileName, code);
                    return false;
                }

                if (rateValue <= 0m)
                {
                    error = string.Format("الملف {0}: سعر العملة {1} يجب أن يكون موجباً.", fileName, code);
                    return false;
                }

                rates[code] = rateValue;
            }

            error = string.Empty;
            return true;
        }
    }
}
