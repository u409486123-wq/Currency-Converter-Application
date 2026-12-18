using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Models;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class AnalyticsForm : Form
    {
        private readonly IRateRepository _rateRepository;
        private readonly IAnalyticsService _analyticsService;

        public AnalyticsForm(IRateRepository rateRepository, IAnalyticsService analyticsService)
        {
            _rateRepository = rateRepository;
            _analyticsService = analyticsService;
            InitializeComponent();
        }

        private void AnalyticsForm_Load(object sender, EventArgs e)
        {
            try
            {
                IReadOnlyList<DateTime> dates = _rateRepository.GetAvailableDates();
                if (dates.Count == 0)
                {
                    MessageBox.Show("لا توجد بيانات أسعار صرف لعرض التحليل.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                dtpFrom.Value = dates[0];
                dtpTo.Value = dates[dates.Count - 1];

                ExchangeRateFile latestFile = _rateRepository.GetLatestFile();
                List<CurrencyRate> currencies = new List<CurrencyRate>();
                foreach (KeyValuePair<string, decimal> entry in latestFile.Rates)
                {
                    if (string.Equals(entry.Key, "USD", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }
                    currencies.Add(new CurrencyRate(entry.Key, CurrencyCatalog.GetArabicName(entry.Key), entry.Value));
                }

                cmbCurrency.DataSource = currencies;
                cmbCurrency.DisplayMember = "DisplayText";
                cmbCurrency.ValueMember = "Code";

                int ilsIndex = currencies.FindIndex(c => string.Equals(c.Code, "ILS", StringComparison.OrdinalIgnoreCase));
                if (ilsIndex >= 0)
                {
                    cmbCurrency.SelectedIndex = ilsIndex;
                }

                RenderChart();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnShowChart_Click(object sender, EventArgs e)
        {
            RenderChart();
        }

        private void RenderChart()
        {
            if (cmbCurrency.SelectedValue == null)
            {
                return;
            }

            DateTime fromDate = dtpFrom.Value.Date;
            DateTime toDate = dtpTo.Value.Date;

            if (fromDate > toDate)
            {
                MessageBox.Show("تاريخ البداية يجب أن يكون أقدم من أو يساوي تاريخ النهاية.", "خطأ في التاريخ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string code = cmbCurrency.SelectedValue.ToString();
                List<HistoricalPoint> points = _analyticsService.GetCurrencyHistory(code, fromDate, toDate);

                if (points.Count == 0)
                {
                    chartRates.Series.Clear();
                    lblDays.Text = "عدد الأيام: 0";
                    lblMin.Text = "أدنى سعر: —";
                    lblMax.Text = "أعلى سعر: —";
                    lblAvg.Text = "المتوسط: —";
                    MessageBox.Show("لا توجد بيانات متوفرة في الفترة المحددة.", "لا توجد بيانات", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                HistoricalStats stats = _analyticsService.CalculateStats(points);

                lblDays.Text = string.Format("عدد الأيام: {0}", stats.AvailableDays);
                lblMin.Text = string.Format("أدنى سعر: {0}", stats.MinRate.ToString("F4", CultureInfo.InvariantCulture));
                lblMax.Text = string.Format("أعلى سعر: {0}", stats.MaxRate.ToString("F4", CultureInfo.InvariantCulture));
                lblAvg.Text = string.Format("المتوسط: {0}", stats.AverageRate.ToString("F4", CultureInfo.InvariantCulture));

                chartRates.Series.Clear();
                chartRates.Titles.Clear();
                chartRates.Titles.Add(string.Format("تطور سعر {0} مقابل الدولار", code));

                Series series = new Series(code)
                {
                    ChartType = SeriesChartType.Line,
                    BorderWidth = 3,
                    Color = Color.FromArgb(13, 148, 136),
                    MarkerStyle = MarkerStyle.Circle,
                    MarkerSize = 7,
                    MarkerColor = Color.FromArgb(30, 41, 59)
                };

                foreach (HistoricalPoint point in points)
                {
                    int idx = series.Points.AddXY(point.Date.ToString("dd-MM-yyyy"), (double)point.Rate);
                    series.Points[idx].ToolTip = string.Format("{0:dd-MM-yyyy}: {1:F4}", point.Date, point.Rate);
                }

                chartRates.Series.Add(series);
                chartRates.ChartAreas[0].RecalculateAxesScale();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ في التحليل", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
