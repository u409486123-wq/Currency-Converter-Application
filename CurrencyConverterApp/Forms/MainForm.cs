using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CurrencyConverterApp.Interfaces;

namespace CurrencyConverterApp.Forms
{
    public partial class MainForm : Form
    {
        private readonly IRateRepository _rateRepository;
        private readonly IConverterService _converterService;
        private readonly IFavoritesService _favoritesService;
        private readonly IAnalyticsService _analyticsService;
        private readonly string _currentUser;

        private bool _sidebarCollapsed;
        private Form _activeChild;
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
            _currentUser = string.IsNullOrWhiteSpace(currentUser) ? "Admin" : currentUser;

            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            lblUser.Text = string.Format("المستخدم: {0}", _currentUser);

            List<string> errors;
            _rateRepository.LoadAllRates(out errors);
            if (errors.Count > 0)
            {
                MessageBox.Show(string.Join("\n", errors), "تنبيه أثناء تحميل البيانات", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            OpenChildForm(new HomeForm(_currentUser), "الرئيسية");
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _favoritesService.Clear();
        }

        private void OpenChildForm(Form child, string title)
        {
            if (_activeChild != null)
            {
                _activeChild.Close();
                _activeChild.Dispose();
                _activeChild = null;
            }

            _activeChild = child;
            child.TopLevel = false;
            child.FormBorderStyle = FormBorderStyle.None;
            child.Dock = DockStyle.Fill;

            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(child);
            lblPageTitle.Text = title;
            child.Show();
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            _sidebarCollapsed = !_sidebarCollapsed;
            pnlSidebar.Width = _sidebarCollapsed ? 60 : 210;

            btnMenu.Text = _sidebarCollapsed ? "≡" : "القائمة";
            btnHome.Text = _sidebarCollapsed ? "ر" : "الرئيسية";
            btnRates.Text = _sidebarCollapsed ? "أ" : "أسعار العملات";
            btnConverter.Text = _sidebarCollapsed ? "ت" : "تحويل العملات";
            btnFavorites.Text = _sidebarCollapsed ? "م" : "المفضلة";
            btnAnalytics.Text = _sidebarCollapsed ? "ح" : "التحليل التاريخي";
            btnLogout.Text = _sidebarCollapsed ? "خ" : "تسجيل الخروج";
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            OpenChildForm(new HomeForm(_currentUser), "الرئيسية");
        }

        private void btnRates_Click(object sender, EventArgs e)
        {
            OpenChildForm(new RatesForm(_rateRepository, _converterService), "أسعار العملات");
        }

        private void btnConverter_Click(object sender, EventArgs e)
        {
            OpenChildForm(new ConverterForm(_rateRepository, _converterService, _favoritesService), "تحويل العملات");
        }

        private void btnFavorites_Click(object sender, EventArgs e)
        {
            FavoritesForm favoritesForm = new FavoritesForm(_favoritesService, OpenConverterWithPair);
            OpenChildForm(favoritesForm, "المفضلة");
        }

        private void btnAnalytics_Click(object sender, EventArgs e)
        {
            OpenChildForm(new AnalyticsForm(_rateRepository, _analyticsService), "التحليل التاريخي");
        }

        private void OpenConverterWithPair(string fromCurrency, string toCurrency)
        {
            ConverterForm converterForm = new ConverterForm(_rateRepository, _converterService, _favoritesService, fromCurrency, toCurrency);
            OpenChildForm(converterForm, "تحويل العملات");
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            _favoritesService.Clear();
            IsLoggingOut = true;
            Close();
        }
    }
}
