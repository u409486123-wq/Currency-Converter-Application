using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Forms
{
    /// <summary>
    /// النافذة الرئيسية للتطبيق: واجهة عرض وتفاعل فقط.
    /// تعتمد على الواجهات البرمجية (Interfaces) دون وضع منطق الحسابات أو قراءة الملفات هنا.
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly IRateRepository _rateRepository;
        private readonly IConverterService _converterService;
        private readonly IFavoritesService _favoritesService;
        private readonly IAnalyticsService _analyticsService;
        private readonly string _currentUser;

        private bool _isInitializingDates;
        public bool IsLoggingOut { get; private set; }

        public MainForm(
            IRateRepository rateRepository,
            IConverterService converterService,
            IFavoritesService favoritesService,
            IAnalyticsService analyticsService,
            string currentUser)
        {
            if (rateRepository == null) throw new ArgumentNullException("rateRepository");
            if (converterService == null) throw new ArgumentNullException("converterService");
            if (favoritesService == null) throw new ArgumentNullException("favoritesService");
            if (analyticsService == null) throw new ArgumentNullException("analyticsService");

            _rateRepository = rateRepository;
            _converterService = converterService;
            _favoritesService = favoritesService;
            _analyticsService = analyticsService;
            _currentUser = string.IsNullOrWhiteSpace(currentUser) ? "مستخدم" : currentUser;

            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            lblUserInfo.Text = string.Format("المستخدم: {0}", _currentUser);
            lblArchivePath.Text = string.Format("مسار مجلد البيانات: {0}", _rateRepository.DataDirectoryPath);
            LoadAllDataAndRefreshUi();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // مسح المفضلة من الذاكرة عند إغلاق البرنامج أو تسجيل الخروج
            _favoritesService.Clear();
        }

        private void LoadAllDataAndRefreshUi()
        {
            try
            {
                List<string> warnings;
                SortedList<DateTime, ExchangeRateFile> archive = _rateRepository.LoadAllRates(out warnings);
                BindArchiveGrid(archive, warnings);

                if (archive.Count == 0)
                {
                    MessageBox.Show(
                        "لم يتم العثور على ملفات أسعار صرف صالحة في مجلد Data.\nيرجى مراجعة تبويب أرشيف الملفات لمعرفة التفاصيل.",
                        "تنبيه البيانات",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                BindDatesAndCurrencies();
                RefreshFavoritesList();
                PerformConversion();
                RunHistoricalAnalysis();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format("حدث خطأ أثناء تحميل البيانات:\n{0}", ex.Message),
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void BindDatesAndCurrencies()
        {
            _isInitializingDates = true;
            try
            {
                IReadOnlyList<DateTime> dates = _rateRepository.GetAvailableDates();
                List<DateTime> descendingDates = new List<DateTime>(dates);
                descendingDates.Reverse();

                cmbRateDate.DataSource = null;
                cmbRateDate.DataSource = descendingDates;
                cmbRateDate.FormatString = "yyyy-MM-dd";

                if (descendingDates.Count > 0)
                {
                    cmbRateDate.SelectedIndex = 0;

                    DateTime minDate = dates[0];
                    DateTime maxDate = dates[dates.Count - 1];
                    dtpStartDate.MinDate = DateTimePicker.MinimumDateTime;
                    dtpStartDate.MaxDate = DateTimePicker.MaximumDateTime;
                    dtpEndDate.MinDate = DateTimePicker.MinimumDateTime;
                    dtpEndDate.MaxDate = DateTimePicker.MaximumDateTime;

                    dtpStartDate.Value = minDate;
                    dtpEndDate.Value = maxDate;

                    LoadCurrenciesForSelectedDate(descendingDates[0]);
                }
            }
            finally
            {
                _isInitializingDates = false;
            }
        }

        private void LoadCurrenciesForSelectedDate(DateTime date)
        {
            IReadOnlyList<CurrencyRate> currencies = _converterService.GetCurrenciesForDate(date);

            string previousFrom = cmbFromCurrency.SelectedValue as string ?? "USD";
            string previousTo = cmbToCurrency.SelectedValue as string ?? "ILS";
            string previousHistFrom = cmbHistFrom.SelectedValue as string ?? "USD";
            string previousHistTo = cmbHistTo.SelectedValue as string ?? "ILS";

            BindCurrencyCombo(cmbFromCurrency, currencies, previousFrom);
            BindCurrencyCombo(cmbToCurrency, currencies, previousTo);
            BindCurrencyCombo(cmbHistFrom, currencies, previousHistFrom);
            BindCurrencyCombo(cmbHistTo, currencies, previousHistTo);

            BindDailyRatesGrid(date, currencies);
        }

        private void BindCurrencyCombo(ComboBox combo, IReadOnlyList<CurrencyRate> currencies, string preferredCode)
        {
            List<CurrencyRate> copy = new List<CurrencyRate>(currencies);
            combo.DataSource = null;
            combo.DisplayMember = "DisplayText";
            combo.ValueMember = "Code";
            combo.DataSource = copy;

            int index = copy.FindIndex(c => string.Equals(c.Code, preferredCode, StringComparison.OrdinalIgnoreCase));
            if (index >= 0)
            {
                combo.SelectedIndex = index;
            }
            else if (copy.Count > 0)
            {
                combo.SelectedIndex = 0;
            }
        }

        private void BindDailyRatesGrid(DateTime date, IReadOnlyList<CurrencyRate> currencies)
        {
            ExchangeRateFile file = _rateRepository.GetByDate(date);
            lblDailyRatesTitle.Text = string.Format("جدول أسعار الصرف لتاريخ {0:yyyy-MM-dd} (مقابل {1})", date, file.BaseCurrency);

            dgvDailyRates.DataSource = null;
            dgvDailyRates.Columns.Clear();

            var rows = new List<object>(currencies.Count);
            foreach (CurrencyRate item in currencies)
            {
                rows.Add(new
                {
                    الرمز = item.Code,
                    العملة = item.ArabicName,
                    السعر = item.Rate.ToString("N4", CultureInfo.InvariantCulture)
                });
            }

            dgvDailyRates.DataSource = rows;
        }

        private void BindArchiveGrid(SortedList<DateTime, ExchangeRateFile> archive, List<string> warnings)
        {
            dgvArchive.DataSource = null;
            var rows = new List<object>(archive.Count);
            foreach (KeyValuePair<DateTime, ExchangeRateFile> item in archive)
            {
                rows.Add(new
                {
                    اسم_الملف = item.Value.FileName,
                    التاريخ = item.Value.Date.ToString("yyyy-MM-dd"),
                    العملة_الأساسية = item.Value.BaseCurrency,
                    عدد_العملات = item.Value.Rates.Count,
                    الملخص = item.Value.GetSummary()
                });
            }
            dgvArchive.DataSource = rows;

            lstWarnings.Items.Clear();
            if (warnings == null || warnings.Count == 0)
            {
                lstWarnings.Items.Add("تم التحقق من جميع الملفات بنجاح دون أي أخطاء أو تحذيرات.");
            }
            else
            {
                foreach (string warning in warnings)
                {
                    lstWarnings.Items.Add("• " + warning);
                }
            }
        }

        private void PerformConversion()
        {
            if (cmbRateDate.SelectedItem == null || cmbFromCurrency.SelectedValue == null || cmbToCurrency.SelectedValue == null)
            {
                return;
            }

            decimal amount;
            if (!decimal.TryParse(txtAmount.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out amount) &&
                !decimal.TryParse(txtAmount.Text.Trim(), NumberStyles.Any, CultureInfo.CurrentCulture, out amount))
            {
                MessageBox.Show(
                    "يرجى إدخال مبلغ رقمي صحيح.",
                    "خطأ في الإدخال",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtAmount.Focus();
                return;
            }

            if (amount < 0m)
            {
                MessageBox.Show(
                    "المبلغ لا يمكن أن يكون سالباً.",
                    "خطأ في الإدخال",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtAmount.Focus();
                return;
            }

            DateTime selectedDate = (DateTime)cmbRateDate.SelectedItem;
            string fromCode = cmbFromCurrency.SelectedValue.ToString();
            string toCode = cmbToCurrency.SelectedValue.ToString();

            ConversionResult result = _converterService.Convert(amount, fromCode, toCode, selectedDate);
            lblResultValue.Text = string.Format("{0:N2} {1}", result.ConvertedAmount, result.ToCurrency);
            lblResultRateInfo.Text = string.Format(
                "{0:N2} {1} = {2:N2} {3}  |  سعر الصرف: 1 {1} = {4:N4} {3}  ({5:yyyy-MM-dd})",
                result.Amount,
                result.FromCurrency,
                result.ConvertedAmount,
                result.ToCurrency,
                result.EffectiveRate,
                result.RateDate);
        }

        private void RefreshFavoritesList()
        {
            IReadOnlyList<CurrencyPair> favorites = _favoritesService.GetFavorites();
            lstFavorites.DataSource = null;
            lstFavorites.DataSource = new List<CurrencyPair>(favorites);
            lstFavorites.DisplayMember = "DisplayName";
        }

        private void RunHistoricalAnalysis()
        {
            if (cmbHistFrom.SelectedValue == null || cmbHistTo.SelectedValue == null)
            {
                return;
            }

            string fromCode = cmbHistFrom.SelectedValue.ToString();
            string toCode = cmbHistTo.SelectedValue.ToString();

            List<HistoricalPoint> points = _analyticsService.GetHistoricalSeries(
                fromCode,
                toCode,
                dtpStartDate.Value.Date,
                dtpEndDate.Value.Date);

            if (points.Count == 0)
            {
                dgvHistory.DataSource = null;
                chartHistory.Series.Clear();
                lblKpiMinValue.Text = "—";
                lblKpiMaxValue.Text = "—";
                lblKpiAvgValue.Text = "—";
                lblKpiChangeValue.Text = "—";
                MessageBox.Show(
                    "لا توجد بيانات تاريخية مطابقة للنطاق والعملتين المحددتين.",
                    "لا توجد بيانات",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            HistoricalStats stats = _analyticsService.CalculateStats(points);

            lblKpiMinValue.Text = string.Format("{0:N4} ({1:MM-dd})", stats.MinRate, stats.MinDate);
            lblKpiMaxValue.Text = string.Format("{0:N4} ({1:MM-dd})", stats.MaxRate, stats.MaxDate);
            lblKpiAvgValue.Text = string.Format("{0:N4}", stats.AverageRate);

            string sign = stats.ChangePercent > 0 ? "+" : string.Empty;
            lblKpiChangeValue.Text = string.Format("{0}{1:N2}% ({0}{2:N4})", sign, stats.ChangePercent, stats.ChangeAmount);
            lblKpiChangeValue.ForeColor = stats.ChangeAmount >= 0
                ? Color.FromArgb(13, 148, 136)
                : Color.FromArgb(220, 38, 38);

            var gridRows = new List<object>(points.Count);
            foreach (HistoricalPoint point in points)
            {
                string changeText = point.DailyChangePercent.HasValue
                    ? string.Format("{0}{1:N2}%", point.DailyChangePercent.Value > 0 ? "+" : "", point.DailyChangePercent.Value)
                    : "—";

                gridRows.Add(new
                {
                    التاريخ = point.FormattedDate,
                    السعر = point.Rate.ToString("N4", CultureInfo.InvariantCulture),
                    التغير_اليومي = changeText
                });
            }
            dgvHistory.DataSource = gridRows;

            RenderHistoryChart(points, fromCode, toCode);
        }

        private void RenderHistoryChart(List<HistoricalPoint> points, string fromCode, string toCode)
        {
            chartHistory.Series.Clear();
            chartHistory.Titles.Clear();
            chartHistory.Titles.Add(string.Format("تطور سعر {0} مقابل {1}", fromCode, toCode));

            Series series = new Series(string.Format("{0}/{1}", fromCode, toCode))
            {
                ChartType = SeriesChartType.Line,
                BorderWidth = 3,
                Color = Color.FromArgb(13, 148, 136),
                MarkerStyle = MarkerStyle.Circle,
                MarkerSize = 7,
                MarkerColor = Color.FromArgb(30, 41, 59),
                IsValueShownAsLabel = false
            };

            foreach (HistoricalPoint point in points)
            {
                int idx = series.Points.AddXY(point.Date.ToString("MM-dd"), (double)point.Rate);
                series.Points[idx].ToolTip = string.Format("{0}: {1:N4}", point.FormattedDate, point.Rate);
            }

            chartHistory.Series.Add(series);
            chartHistory.ChartAreas[0].RecalculateAxesScale();
        }

        private void cmbRateDate_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isInitializingDates || cmbRateDate.SelectedItem == null)
            {
                return;
            }

            try
            {
                DateTime selectedDate = (DateTime)cmbRateDate.SelectedItem;
                LoadCurrenciesForSelectedDate(selectedDate);
                PerformConversion();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            try
            {
                PerformConversion();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ في التحويل", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSwapCurrencies_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbFromCurrency.SelectedIndex < 0 || cmbToCurrency.SelectedIndex < 0)
                {
                    return;
                }

                object fromVal = cmbFromCurrency.SelectedValue;
                object toVal = cmbToCurrency.SelectedValue;

                cmbFromCurrency.SelectedValue = toVal;
                cmbToCurrency.SelectedValue = fromVal;
                PerformConversion();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddFavorite_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbFromCurrency.SelectedValue == null || cmbToCurrency.SelectedValue == null)
                {
                    return;
                }

                string fromCode = cmbFromCurrency.SelectedValue.ToString();
                string toCode = cmbToCurrency.SelectedValue.ToString();

                string message;
                bool added = _favoritesService.AddFavorite(fromCode, toCode, out message);
                RefreshFavoritesList();

                MessageBox.Show(
                    message,
                    added ? "تمت الإضافة" : "تنبيه",
                    MessageBoxButtons.OK,
                    added ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRemoveFavorite_Click(object sender, EventArgs e)
        {
            try
            {
                CurrencyPair pair = lstFavorites.SelectedItem as CurrencyPair;
                if (pair != null)
                {
                    _favoritesService.RemoveFavorite(pair.FromCurrency, pair.ToCurrency);
                    RefreshFavoritesList();
                }
                else
                {
                    MessageBox.Show("يرجى تحديد زوج عملات من القائمة لحذفه.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearFavorites_Click(object sender, EventArgs e)
        {
            _favoritesService.Clear();
            RefreshFavoritesList();
        }

        private void lstFavorites_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                CurrencyPair pair = lstFavorites.SelectedItem as CurrencyPair;
                if (pair != null)
                {
                    cmbFromCurrency.SelectedValue = pair.FromCurrency;
                    cmbToCurrency.SelectedValue = pair.ToCurrency;
                    PerformConversion();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAnalyze_Click(object sender, EventArgs e)
        {
            try
            {
                RunHistoricalAnalysis();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ في التحليل", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReloadFiles_Click(object sender, EventArgs e)
        {
            LoadAllDataAndRefreshUi();
            MessageBox.Show("تم تحديث وقراءة ملفات الأسعار بنجاح.", "تحديث", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            // مسح المفضلة في الذاكرة عند تسجيل الخروج والعودة إلى شاشة الدخول
            _favoritesService.Clear();
            IsLoggingOut = true;
            Close();
        }
    }
}
