using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Forms
{
    public partial class RatesForm : Form
    {
        private readonly IRateRepository _rateRepository;
        private readonly IConverterService _converterService;
        private bool _isLoadingDates;

        public RatesForm(IRateRepository rateRepository, IConverterService converterService)
        {
            _rateRepository = rateRepository;
            _converterService = converterService;
            InitializeComponent();
            ConfigureColumns();
        }

        private void ConfigureColumns()
        {
            dgvRates.Columns.Clear();

            dgvRates.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Code",
                HeaderText = "الرمز",
                DataPropertyName = "Code"
            });

            dgvRates.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Name",
                HeaderText = "العملة",
                DataPropertyName = "Name"
            });

            dgvRates.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Rate",
                HeaderText = "لكل دولار",
                DataPropertyName = "Rate"
            });
        }

        private void RatesForm_Load(object sender, EventArgs e)
        {
            BindDates();
        }

        private void BindDates()
        {
            _isLoadingDates = true;
            try
            {
                IReadOnlyList<DateTime> dates = _rateRepository.GetAvailableDates();
                cmbDates.DataSource = null;

                if (dates.Count == 0)
                {
                    dgvRates.DataSource = null;
                    lblStatus.Text = "لا توجد بيانات أسعار صرف.";
                    return;
                }

                List<DateTime> ordered = new List<DateTime>(dates);
                cmbDates.DataSource = ordered;
                cmbDates.FormatString = "dd-MM-yyyy";
                cmbDates.FormattingEnabled = true;
                cmbDates.SelectedIndex = ordered.Count - 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isLoadingDates = false;
            }

            if (cmbDates.SelectedItem != null)
            {
                LoadRatesForDate((DateTime)cmbDates.SelectedItem);
            }
        }

        private void LoadRatesForDate(DateTime date)
        {
            try
            {
                IReadOnlyList<CurrencyRate> currencies = _converterService.GetCurrenciesForDate(date);
                var rows = new List<object>(currencies.Count);

                foreach (CurrencyRate item in currencies)
                {
                    rows.Add(new
                    {
                        Code = item.Code,
                        Name = item.ArabicName,
                        Rate = item.Rate.ToString("F4", CultureInfo.InvariantCulture)
                    });
                }

                dgvRates.DataSource = rows;
                lblStatus.Text = string.Format("عدد العملات: {0} | التاريخ: {1:dd-MM-yyyy}", currencies.Count, date);
            }
            catch (Exception ex)
            {
                dgvRates.DataSource = null;
                lblStatus.Text = "تعذر تحميل الأسعار.";
                MessageBox.Show(ex.Message, "خطأ في القراءة", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbDates_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoadingDates || cmbDates.SelectedItem == null)
            {
                return;
            }

            LoadRatesForDate((DateTime)cmbDates.SelectedItem);
        }

        private void btnImportJson_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "ملفات JSON (*.json)|*.json";
                dialog.Multiselect = true;
                dialog.Title = "استيراد ملفات أسعار الصرف (JSON)";

                if (dialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    List<string> errors;
                    int imported = _rateRepository.ImportFiles(dialog.FileNames, out errors);
                    BindDates();

                    if (errors.Count > 0)
                    {
                        MessageBox.Show(
                            string.Format("تم استيراد {0} ملف بنجاح.\n\nملفات مرفوضة:\n{1}", imported, string.Join("\n", errors)),
                            "نتيجة الاستيراد",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }
                    else
                    {
                        MessageBox.Show(
                            string.Format("تم استيراد {0} ملف بنجاح.", imported),
                            "تم الاستيراد",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "خطأ في الاستيراد", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
