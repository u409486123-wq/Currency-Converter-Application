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
    /// <summary>
    /// مستودع قراءة ملفات أسعار الصرف اليومية بصيغة JSON من مجلد Data.
    /// يرث من BaseRateService وينفذ الواجهة IRateRepository.
    /// </summary>
    public class JsonRateRepository : BaseRateService, IRateRepository
    {
        // تركيب البيانات المطلوب: SortedList<DateTime, ExchangeRateFile> للأرشيف المرتب زمنياً
        private SortedList<DateTime, ExchangeRateFile> _archive;

        public override string ServiceName
        {
            get { return "مستودع ملفات JSON لأسعار الصرف"; }
        }

        public string DataDirectoryPath { get; private set; }

        public JsonRateRepository(string dataDirectoryPath = null)
        {
            DataDirectoryPath = string.IsNullOrWhiteSpace(dataDirectoryPath)
                ? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data")
                : dataDirectoryPath;

            _archive = new SortedList<DateTime, ExchangeRateFile>();
        }

        public SortedList<DateTime, ExchangeRateFile> LoadAllRates(out List<string> warnings)
        {
            warnings = new List<string>();
            SortedList<DateTime, ExchangeRateFile> loadedArchive = new SortedList<DateTime, ExchangeRateFile>();

            if (!Directory.Exists(DataDirectoryPath))
            {
                warnings.Add(string.Format("مجلد البيانات غير موجود: {0}", DataDirectoryPath));
                _archive = loadedArchive;
                return _archive;
            }

            string[] jsonFiles = Directory.GetFiles(DataDirectoryPath, "*.json", SearchOption.TopDirectoryOnly);
            if (jsonFiles.Length == 0)
            {
                warnings.Add("لا توجد ملفات JSON داخل مجلد البيانات (Data).");
                _archive = loadedArchive;
                return _archive;
            }

            JavaScriptSerializer serializer = new JavaScriptSerializer();

            foreach (string filePath in jsonFiles)
            {
                string fileName = Path.GetFileName(filePath);
                try
                {
                    string rawJson = File.ReadAllText(filePath);
                    if (string.IsNullOrWhiteSpace(rawJson))
                    {
                        warnings.Add(string.Format("تم تجاهل الملف {0} لأنه فارغ.", fileName));
                        continue;
                    }

                    Dictionary<string, object> root = serializer.Deserialize<Dictionary<string, object>>(rawJson);
                    if (root == null)
                    {
                        warnings.Add(string.Format("تم تجاهل الملف {0}: بنية JSON غير صالحة.", fileName));
                        continue;
                    }

                    DateTime parsedDate;
                    string dateError;
                    if (!TryParseDateField(root, fileName, out parsedDate, out dateError))
                    {
                        warnings.Add(dateError);
                        continue;
                    }

                    object baseObj;
                    if (!root.TryGetValue("base", out baseObj) || baseObj == null || string.IsNullOrWhiteSpace(baseObj.ToString()))
                    {
                        warnings.Add(string.Format("تم تجاهل الملف {0}: حقل العملة الأساسية (base) مفقود أو فارغ.", fileName));
                        continue;
                    }
                    string baseCurrency = baseObj.ToString().Trim().ToUpperInvariant();

                    Dictionary<string, decimal> rates;
                    string ratesError;
                    if (!TryParseRatesField(root, fileName, out rates, out ratesError))
                    {
                        warnings.Add(ratesError);
                        continue;
                    }

                    ExchangeRateFile rateFile = new ExchangeRateFile(parsedDate, baseCurrency, rates, fileName);
                    string validationError;
                    if (!rateFile.IsValid(out validationError))
                    {
                        warnings.Add(string.Format("تم تجاهل الملف {0}: {1}", fileName, validationError));
                        continue;
                    }

                    if (loadedArchive.ContainsKey(rateFile.Date))
                    {
                        warnings.Add(string.Format("تم تجاهل الملف {0}: يوجد ملف آخر مسجل لنفس التاريخ ({1:yyyy-MM-dd}).", fileName, rateFile.Date));
                        continue;
                    }

                    loadedArchive.Add(rateFile.Date, rateFile);
                }
                catch (Exception ex)
                {
                    warnings.Add(string.Format("تعذر قراءة الملف {0}: {1}", fileName, ex.Message));
                }
            }

            _archive = loadedArchive;
            return _archive;
        }

        public SortedList<DateTime, ExchangeRateFile> GetArchive()
        {
            return _archive;
        }

        public ExchangeRateFile GetLatestFile()
        {
            if (_archive == null || _archive.Count == 0)
            {
                throw new InvalidOperationException("لا توجد ملفات أسعار صرف صالحة محملة حالياً.");
            }

            return _archive.Values[_archive.Count - 1];
        }

        public ExchangeRateFile GetByDate(DateTime date)
        {
            DateTime key = date.Date;
            ExchangeRateFile file;
            if (_archive == null || !_archive.TryGetValue(key, out file))
            {
                throw new KeyNotFoundException(string.Format("لا تتوفر بيانات أسعار صرف للتاريخ {0:yyyy-MM-dd}.", key));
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

        private bool TryParseDateField(
            Dictionary<string, object> root,
            string fileName,
            out DateTime parsedDate,
            out string error)
        {
            parsedDate = DateTime.MinValue;
            object dateObj;
            if (!root.TryGetValue("date", out dateObj) || dateObj == null)
            {
                error = string.Format("تم تجاهل الملف {0}: حقل التاريخ (date) مفقود.", fileName);
                return false;
            }

            string dateText = dateObj.ToString().Trim();
            if (!DateTime.TryParseExact(
                    dateText,
                    new[] { "yyyy-MM-dd", "yyyy/MM/dd" },
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out parsedDate))
            {
                error = string.Format("تم تجاهل الملف {0}: صيغة التاريخ '{1}' غير صالحة (المتوقع yyyy-MM-dd).", fileName, dateText);
                return false;
            }

            error = string.Empty;
            return true;
        }

        private bool TryParseRatesField(
            Dictionary<string, object> root,
            string fileName,
            out Dictionary<string, decimal> rates,
            out string error)
        {
            rates = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

            object ratesObj;
            if (!root.TryGetValue("rates", out ratesObj) || !(ratesObj is IDictionary))
            {
                error = string.Format("تم تجاهل الملف {0}: حقل الأسعار (rates) مفقود أو ليس كائناً صالحاً.", fileName);
                return false;
            }

            IDictionary rawRates = (IDictionary)ratesObj;
            foreach (DictionaryEntry entry in rawRates)
            {
                string code = entry.Key != null ? entry.Key.ToString().Trim().ToUpperInvariant() : string.Empty;
                if (string.IsNullOrWhiteSpace(code))
                {
                    error = string.Format("تم تجاهل الملف {0}: يحتوي على رمز عملة فارغ.", fileName);
                    return false;
                }

                if (entry.Value == null)
                {
                    error = string.Format("تم تجاهل الملف {0}: قيمة سعر الصرف للعملة {1} فارغة.", fileName, code);
                    return false;
                }

                string rawValue = Convert.ToString(entry.Value, CultureInfo.InvariantCulture);
                decimal rateValue;
                if (!decimal.TryParse(rawValue, NumberStyles.Any, CultureInfo.InvariantCulture, out rateValue))
                {
                    error = string.Format("تم تجاهل الملف {0}: قيمة غير رقمية للعملة {1}.", fileName, code);
                    return false;
                }

                if (rateValue <= 0m)
                {
                    error = string.Format("تم تجاهل الملف {0}: سعر العملة {1} يجب أن يكون أكبر من صفر.", fileName, code);
                    return false;
                }

                rates[code] = rateValue;
            }

            error = string.Empty;
            return true;
        }
    }
}
