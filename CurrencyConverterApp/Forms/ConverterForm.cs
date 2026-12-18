using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Forms
{
    public partial class ConverterForm : Form
    {
        private readonly IRateRepository _rateRepository;
        private readonly IConverterService _converterService;
        private readonly IFavoritesService _favoritesService;

        private string _initialFrom;
        private string _initialTo;
        private DateTime _latestDate;
        private bool _isInitializing;

        public ConverterForm(
            IRateRepository rateRepository,
            IConverterService converterService,
            IFavoritesService favoritesService,
            string initialFrom = "USD",
            string initialTo = "ILS")
        {
            _rateRepository = rateRepository;
            _converterService = converterService;
            _favoritesService = favoritesService;
            _initialFrom = string.IsNullOrWhiteSpace(initialFrom) ? "USD" : initialFrom;
            _initialTo = string.IsNullOrWhiteSpace(initialTo) ? "ILS" : initialTo;
            InitializeComponent();
        }

        private void ConverterForm_Load(object sender, EventArgs e)
        {
            _isInitializing = true;
            try
            {
                ExchangeRateFile latestFile = _rateRepository.GetLatestFile();
                _latestDate = latestFile.Date;
                lblLatestDate.Text = string.Format("أحدث نشرة: {0:dd-MM-yyyy}", _latestDate);

                IReadOnlyList<CurrencyRate> currencies = _converterService.GetCurrenciesForDate(_latestDate);
                BindCombo(cmbFrom, currencies, _initialFrom);
                BindCombo(cmbTo, currencies, _initialTo);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                _isInitializing = false;
            }

            CalculateConversion(false);
        }

        private void BindCombo(ComboBox combo, IReadOnlyList<CurrencyRate> currencies, string preferredCode)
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

        private void InputChanged(object sender, EventArgs e)
        {
            if (!_isInitializing)
            {
                CalculateConversion(false);
            }
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            CalculateConversion(true);
        }

        private void btnSwap_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedValue == null || cmbTo.SelectedValue == null)
            {
                return;
            }

            _isInitializing = true;
            try
            {
                object fromVal = cmbFrom.SelectedValue;
                object toVal = cmbTo.SelectedValue;
                cmbFrom.SelectedValue = toVal;
                cmbTo.SelectedValue = fromVal;
            }
            finally
            {
                _isInitializing = false;
            }

            CalculateConversion(false);
        }

        private void btnAddFavorite_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedValue == null || cmbTo.SelectedValue == null)
            {
                return;
            }

            try
            {
                string fromCode = cmbFrom.SelectedValue.ToString();
                string toCode = cmbTo.SelectedValue.ToString();
                string message;
                bool added = _favoritesService.AddFavorite(fromCode, toCode, out message);

                MessageBox.Show(
                    message,
                    added ? "المفضلة" : "تنبيه",
                    MessageBoxButtons.OK,
                    added ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CalculateConversion(bool showValidationAlert)
        {
            if (cmbFrom.SelectedValue == null || cmbTo.SelectedValue == null)
            {
                return;
            }

            string rawAmount = txtAmount.Text.Trim();
            if (string.IsNullOrEmpty(rawAmount))
            {
                txtResult.Clear();
                lblUnitRate.Text = "—";
                return;
            }

            decimal amount;
            if (!decimal.TryParse(rawAmount, NumberStyles.Any, CultureInfo.InvariantCulture, out amount) &&
                !decimal.TryParse(rawAmount, NumberStyles.Any, CultureInfo.CurrentCulture, out amount))
            {
                txtResult.Clear();
                lblUnitRate.Text = "يرجى إدخال مبلغ رقمي صحيح.";
                if (showValidationAlert)
                {
                    MessageBox.Show("يرجى إدخال مبلغ رقمي صحيح.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                return;
            }

            if (amount < 0m)
            {
                txtResult.Clear();
                lblUnitRate.Text = "المبلغ لا يمكن أن يكون سالباً.";
                if (showValidationAlert)
                {
                    MessageBox.Show("المبلغ يجب أن يكون صفراً أو أكبر.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                return;
            }

            try
            {
                string fromCode = cmbFrom.SelectedValue.ToString();
                string toCode = cmbTo.SelectedValue.ToString();

                ConversionResult result = _converterService.Convert(amount, fromCode, toCode, _latestDate);
                txtResult.Text = result.ConvertedAmount.ToString("F4", CultureInfo.InvariantCulture);
                lblUnitRate.Text = string.Format("1 {0} = {1:F4} {2}", result.FromCurrency, result.EffectiveRate, result.ToCurrency);
            }
            catch (Exception ex)
            {
                txtResult.Clear();
                if (showValidationAlert)
                {
                    MessageBox.Show(ex.Message, "خطأ في التحويل", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
