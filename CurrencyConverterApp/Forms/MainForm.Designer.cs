using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CurrencyConverterApp.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlHeader;
        private Label lblHeaderTitle;
        private Label lblUserInfo;
        private Button btnReloadFiles;
        private Button btnLogout;

        private TabControl tabMain;
        private TabPage tabConverter;
        private TabPage tabAnalytics;
        private TabPage tabArchive;

        // Tab 1: Converter & Daily Rates
        private Panel pnlConverterCard;
        private Label lblConverterTitle;
        private Label lblRateDate;
        private ComboBox cmbRateDate;
        private Label lblAmount;
        private TextBox txtAmount;
        private Label lblFromCurrency;
        private ComboBox cmbFromCurrency;
        private Button btnSwapCurrencies;
        private Label lblToCurrency;
        private ComboBox cmbToCurrency;
        private Button btnConvert;
        private Button btnAddFavorite;
        private Panel pnlResultBox;
        private Label lblResultValue;
        private Label lblResultRateInfo;

        private Panel pnlFavoritesCard;
        private Label lblFavoritesTitle;
        private ListBox lstFavorites;
        private Button btnRemoveFavorite;
        private Button btnClearFavorites;
        private Label lblFavoritesNote;

        private Panel pnlDailyRatesCard;
        private Label lblDailyRatesTitle;
        private DataGridView dgvDailyRates;

        // Tab 2: Historical Analytics & Chart
        private Panel pnlAnalyticsFilter;
        private Label lblHistFrom;
        private ComboBox cmbHistFrom;
        private Label lblHistTo;
        private ComboBox cmbHistTo;
        private Label lblStartDate;
        private DateTimePicker dtpStartDate;
        private Label lblEndDate;
        private DateTimePicker dtpEndDate;
        private Button btnAnalyze;

        private Panel pnlKpiContainer;
        private Panel pnlKpiMin;
        private Label lblKpiMinTitle;
        private Label lblKpiMinValue;
        private Panel pnlKpiMax;
        private Label lblKpiMaxTitle;
        private Label lblKpiMaxValue;
        private Panel pnlKpiAvg;
        private Label lblKpiAvgTitle;
        private Label lblKpiAvgValue;
        private Panel pnlKpiChange;
        private Label lblKpiChangeTitle;
        private Label lblKpiChangeValue;

        private SplitContainer splitAnalytics;
        private DataGridView dgvHistory;
        private Chart chartHistory;

        // Tab 3: Archive & Validation
        private Panel pnlArchiveTop;
        private Label lblArchivePath;
        private Button btnRefreshArchive;
        private SplitContainer splitArchive;
        private DataGridView dgvArchive;
        private GroupBox grpWarnings;
        private ListBox lstWarnings;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new Panel();
            this.lblHeaderTitle = new Label();
            this.lblUserInfo = new Label();
            this.btnReloadFiles = new Button();
            this.btnLogout = new Button();

            this.tabMain = new TabControl();
            this.tabConverter = new TabPage();
            this.tabAnalytics = new TabPage();
            this.tabArchive = new TabPage();

            // Tab 1 controls
            this.pnlConverterCard = new Panel();
            this.lblConverterTitle = new Label();
            this.lblRateDate = new Label();
            this.cmbRateDate = new ComboBox();
            this.lblAmount = new Label();
            this.txtAmount = new TextBox();
            this.lblFromCurrency = new Label();
            this.cmbFromCurrency = new ComboBox();
            this.btnSwapCurrencies = new Button();
            this.lblToCurrency = new Label();
            this.cmbToCurrency = new ComboBox();
            this.btnConvert = new Button();
            this.btnAddFavorite = new Button();
            this.pnlResultBox = new Panel();
            this.lblResultValue = new Label();
            this.lblResultRateInfo = new Label();

            this.pnlFavoritesCard = new Panel();
            this.lblFavoritesTitle = new Label();
            this.lstFavorites = new ListBox();
            this.btnRemoveFavorite = new Button();
            this.btnClearFavorites = new Button();
            this.lblFavoritesNote = new Label();

            this.pnlDailyRatesCard = new Panel();
            this.lblDailyRatesTitle = new Label();
            this.dgvDailyRates = new DataGridView();

            // Tab 2 controls
            this.pnlAnalyticsFilter = new Panel();
            this.lblHistFrom = new Label();
            this.cmbHistFrom = new ComboBox();
            this.lblHistTo = new Label();
            this.cmbHistTo = new ComboBox();
            this.lblStartDate = new Label();
            this.dtpStartDate = new DateTimePicker();
            this.lblEndDate = new Label();
            this.dtpEndDate = new DateTimePicker();
            this.btnAnalyze = new Button();

            this.pnlKpiContainer = new Panel();
            this.pnlKpiMin = new Panel();
            this.lblKpiMinTitle = new Label();
            this.lblKpiMinValue = new Label();
            this.pnlKpiMax = new Panel();
            this.lblKpiMaxTitle = new Label();
            this.lblKpiMaxValue = new Label();
            this.pnlKpiAvg = new Panel();
            this.lblKpiAvgTitle = new Label();
            this.lblKpiAvgValue = new Label();
            this.pnlKpiChange = new Panel();
            this.lblKpiChangeTitle = new Label();
            this.lblKpiChangeValue = new Label();

            this.splitAnalytics = new SplitContainer();
            this.dgvHistory = new DataGridView();
            this.chartHistory = new Chart();

            // Tab 3 controls
            this.pnlArchiveTop = new Panel();
            this.lblArchivePath = new Label();
            this.btnRefreshArchive = new Button();
            this.splitArchive = new SplitContainer();
            this.dgvArchive = new DataGridView();
            this.grpWarnings = new GroupBox();
            this.lstWarnings = new ListBox();

            this.pnlHeader.SuspendLayout();
            this.tabMain.SuspendLayout();
            this.tabConverter.SuspendLayout();
            this.tabAnalytics.SuspendLayout();
            this.tabArchive.SuspendLayout();
            this.pnlConverterCard.SuspendLayout();
            this.pnlResultBox.SuspendLayout();
            this.pnlFavoritesCard.SuspendLayout();
            this.pnlDailyRatesCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDailyRates)).BeginInit();
            this.pnlAnalyticsFilter.SuspendLayout();
            this.pnlKpiContainer.SuspendLayout();
            this.pnlKpiMin.SuspendLayout();
            this.pnlKpiMax.SuspendLayout();
            this.pnlKpiAvg.SuspendLayout();
            this.pnlKpiChange.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitAnalytics)).BeginInit();
            this.splitAnalytics.Panel1.SuspendLayout();
            this.splitAnalytics.Panel2.SuspendLayout();
            this.splitAnalytics.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartHistory)).BeginInit();
            this.pnlArchiveTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitArchive)).BeginInit();
            this.splitArchive.Panel1.SuspendLayout();
            this.splitArchive.Panel2.SuspendLayout();
            this.splitArchive.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvArchive)).BeginInit();
            this.grpWarnings.SuspendLayout();
            this.SuspendLayout();

            // pnlHeader
            this.pnlHeader.BackColor = Color.FromArgb(30, 41, 59);
            this.pnlHeader.Dock = DockStyle.Top;
            this.pnlHeader.Height = 64;
            this.pnlHeader.Padding = new Padding(16, 10, 16, 10);
            this.pnlHeader.Controls.Add(this.btnLogout);
            this.pnlHeader.Controls.Add(this.btnReloadFiles);
            this.pnlHeader.Controls.Add(this.lblUserInfo);
            this.pnlHeader.Controls.Add(this.lblHeaderTitle);

            // lblHeaderTitle
            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = Color.White;
            this.lblHeaderTitle.Location = new Point(16, 17);
            this.lblHeaderTitle.Text = "نظام تحويل العملات والتحليل التاريخي";

            // lblUserInfo
            this.lblUserInfo.AutoSize = true;
            this.lblUserInfo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblUserInfo.Font = new Font("Segoe UI", 9.5F);
            this.lblUserInfo.ForeColor = Color.FromArgb(203, 213, 225);
            this.lblUserInfo.Location = new Point(620, 22);
            this.lblUserInfo.Text = "المستخدم: admin";

            // btnReloadFiles
            this.btnReloadFiles.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnReloadFiles.BackColor = Color.FromArgb(13, 148, 136);
            this.btnReloadFiles.FlatStyle = FlatStyle.Flat;
            this.btnReloadFiles.FlatAppearance.BorderSize = 0;
            this.btnReloadFiles.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnReloadFiles.ForeColor = Color.White;
            this.btnReloadFiles.Location = new Point(780, 15);
            this.btnReloadFiles.Size = new Size(135, 34);
            this.btnReloadFiles.Text = "تحديث الملفات";
            this.btnReloadFiles.Cursor = Cursors.Hand;
            this.btnReloadFiles.Click += new System.EventHandler(this.btnReloadFiles_Click);

            // btnLogout
            this.btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnLogout.BackColor = Color.FromArgb(220, 38, 38);
            this.btnLogout.FlatStyle = FlatStyle.Flat;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnLogout.ForeColor = Color.White;
            this.btnLogout.Location = new Point(925, 15);
            this.btnLogout.Size = new Size(125, 34);
            this.btnLogout.Text = "تسجيل الخروج";
            this.btnLogout.Cursor = Cursors.Hand;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            // tabMain
            this.tabMain.Dock = DockStyle.Fill;
            this.tabMain.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.tabMain.Controls.Add(this.tabConverter);
            this.tabMain.Controls.Add(this.tabAnalytics);
            this.tabMain.Controls.Add(this.tabArchive);

            // tabConverter
            this.tabConverter.BackColor = Color.FromArgb(241, 245, 249);
            this.tabConverter.Padding = new Padding(12);
            this.tabConverter.Text = "محول العملات والأسعار اليومية";
            this.tabConverter.Controls.Add(this.pnlDailyRatesCard);
            this.tabConverter.Controls.Add(this.pnlFavoritesCard);
            this.tabConverter.Controls.Add(this.pnlConverterCard);

            // pnlConverterCard
            this.pnlConverterCard.BackColor = Color.White;
            this.pnlConverterCard.BorderStyle = BorderStyle.FixedSingle;
            this.pnlConverterCard.Location = new Point(15, 15);
            this.pnlConverterCard.Size = new Size(620, 355);
            this.pnlConverterCard.Controls.Add(this.pnlResultBox);
            this.pnlConverterCard.Controls.Add(this.btnAddFavorite);
            this.pnlConverterCard.Controls.Add(this.btnConvert);
            this.pnlConverterCard.Controls.Add(this.cmbToCurrency);
            this.pnlConverterCard.Controls.Add(this.lblToCurrency);
            this.pnlConverterCard.Controls.Add(this.btnSwapCurrencies);
            this.pnlConverterCard.Controls.Add(this.cmbFromCurrency);
            this.pnlConverterCard.Controls.Add(this.lblFromCurrency);
            this.pnlConverterCard.Controls.Add(this.txtAmount);
            this.pnlConverterCard.Controls.Add(this.lblAmount);
            this.pnlConverterCard.Controls.Add(this.cmbRateDate);
            this.pnlConverterCard.Controls.Add(this.lblRateDate);
            this.pnlConverterCard.Controls.Add(this.lblConverterTitle);

            this.lblConverterTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblConverterTitle.ForeColor = Color.FromArgb(30, 41, 59);
            this.lblConverterTitle.Location = new Point(18, 12);
            this.lblConverterTitle.Size = new Size(580, 28);
            this.lblConverterTitle.Text = "حاسبة تحويل العملات";

            this.lblRateDate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblRateDate.Location = new Point(18, 52);
            this.lblRateDate.Size = new Size(275, 22);
            this.lblRateDate.Text = "تاريخ نشرة الأسعار:";

            this.cmbRateDate.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbRateDate.Font = new Font("Segoe UI", 10F);
            this.cmbRateDate.Location = new Point(18, 76);
            this.cmbRateDate.Size = new Size(275, 28);
            this.cmbRateDate.SelectedIndexChanged += new System.EventHandler(this.cmbRateDate_SelectedIndexChanged);

            this.lblAmount.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblAmount.Location = new Point(315, 52);
            this.lblAmount.Size = new Size(280, 22);
            this.lblAmount.Text = "المبلغ:";

            this.txtAmount.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.txtAmount.Location = new Point(315, 76);
            this.txtAmount.Size = new Size(280, 28);
            this.txtAmount.Text = "100";

            this.lblFromCurrency.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblFromCurrency.Location = new Point(18, 116);
            this.lblFromCurrency.Size = new Size(250, 22);
            this.lblFromCurrency.Text = "من عملة:";

            this.cmbFromCurrency.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbFromCurrency.Font = new Font("Segoe UI", 10F);
            this.cmbFromCurrency.Location = new Point(18, 140);
            this.cmbFromCurrency.Size = new Size(250, 28);

            this.btnSwapCurrencies.BackColor = Color.FromArgb(226, 232, 240);
            this.btnSwapCurrencies.FlatStyle = FlatStyle.Flat;
            this.btnSwapCurrencies.FlatAppearance.BorderSize = 0;
            this.btnSwapCurrencies.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnSwapCurrencies.Location = new Point(280, 138);
            this.btnSwapCurrencies.Size = new Size(50, 32);
            this.btnSwapCurrencies.Text = "⇄";
            this.btnSwapCurrencies.Cursor = Cursors.Hand;
            this.btnSwapCurrencies.Click += new System.EventHandler(this.btnSwapCurrencies_Click);

            this.lblToCurrency.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblToCurrency.Location = new Point(345, 116);
            this.lblToCurrency.Size = new Size(250, 22);
            this.lblToCurrency.Text = "إلى عملة:";

            this.cmbToCurrency.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbToCurrency.Font = new Font("Segoe UI", 10F);
            this.cmbToCurrency.Location = new Point(345, 140);
            this.cmbToCurrency.Size = new Size(250, 28);

            this.btnConvert.BackColor = Color.FromArgb(13, 148, 136);
            this.btnConvert.FlatStyle = FlatStyle.Flat;
            this.btnConvert.FlatAppearance.BorderSize = 0;
            this.btnConvert.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.btnConvert.ForeColor = Color.White;
            this.btnConvert.Location = new Point(18, 186);
            this.btnConvert.Size = new Size(340, 40);
            this.btnConvert.Text = "تحويل الآن";
            this.btnConvert.Cursor = Cursors.Hand;
            this.btnConvert.Click += new System.EventHandler(this.btnConvert_Click);

            this.btnAddFavorite.BackColor = Color.FromArgb(217, 119, 6);
            this.btnAddFavorite.FlatStyle = FlatStyle.Flat;
            this.btnAddFavorite.FlatAppearance.BorderSize = 0;
            this.btnAddFavorite.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnAddFavorite.ForeColor = Color.White;
            this.btnAddFavorite.Location = new Point(372, 186);
            this.btnAddFavorite.Size = new Size(223, 40);
            this.btnAddFavorite.Text = "★ إضافة إلى المفضلة";
            this.btnAddFavorite.Cursor = Cursors.Hand;
            this.btnAddFavorite.Click += new System.EventHandler(this.btnAddFavorite_Click);

            this.pnlResultBox.BackColor = Color.FromArgb(240, 253, 250);
            this.pnlResultBox.BorderStyle = BorderStyle.FixedSingle;
            this.pnlResultBox.Location = new Point(18, 240);
            this.pnlResultBox.Size = new Size(577, 98);
            this.pnlResultBox.Controls.Add(this.lblResultRateInfo);
            this.pnlResultBox.Controls.Add(this.lblResultValue);

            this.lblResultValue.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblResultValue.ForeColor = Color.FromArgb(15, 118, 110);
            this.lblResultValue.Location = new Point(12, 10);
            this.lblResultValue.Size = new Size(550, 42);
            this.lblResultValue.Text = "—";
            this.lblResultValue.TextAlign = ContentAlignment.MiddleCenter;

            this.lblResultRateInfo.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.lblResultRateInfo.ForeColor = Color.FromArgb(51, 65, 85);
            this.lblResultRateInfo.Location = new Point(12, 56);
            this.lblResultRateInfo.Size = new Size(550, 28);
            this.lblResultRateInfo.Text = "اختر العملات واضغط على تحويل الآن";
            this.lblResultRateInfo.TextAlign = ContentAlignment.MiddleCenter;

            // pnlFavoritesCard
            this.pnlFavoritesCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.pnlFavoritesCard.BackColor = Color.White;
            this.pnlFavoritesCard.BorderStyle = BorderStyle.FixedSingle;
            this.pnlFavoritesCard.Location = new Point(650, 15);
            this.pnlFavoritesCard.Size = new Size(385, 355);
            this.pnlFavoritesCard.Controls.Add(this.lblFavoritesNote);
            this.pnlFavoritesCard.Controls.Add(this.btnClearFavorites);
            this.pnlFavoritesCard.Controls.Add(this.btnRemoveFavorite);
            this.pnlFavoritesCard.Controls.Add(this.lstFavorites);
            this.pnlFavoritesCard.Controls.Add(this.lblFavoritesTitle);

            this.lblFavoritesTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblFavoritesTitle.ForeColor = Color.FromArgb(30, 41, 59);
            this.lblFavoritesTitle.Location = new Point(14, 12);
            this.lblFavoritesTitle.Size = new Size(355, 28);
            this.lblFavoritesTitle.Text = "الأزواج المفضلة (في الذاكرة)";

            this.lstFavorites.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.lstFavorites.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.lstFavorites.Location = new Point(14, 48);
            this.lstFavorites.Size = new Size(355, 210);
            this.lstFavorites.DoubleClick += new System.EventHandler(this.lstFavorites_DoubleClick);

            this.btnRemoveFavorite.BackColor = Color.FromArgb(226, 232, 240);
            this.btnRemoveFavorite.FlatStyle = FlatStyle.Flat;
            this.btnRemoveFavorite.FlatAppearance.BorderSize = 0;
            this.btnRemoveFavorite.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnRemoveFavorite.ForeColor = Color.FromArgb(30, 41, 59);
            this.btnRemoveFavorite.Location = new Point(14, 268);
            this.btnRemoveFavorite.Size = new Size(170, 36);
            this.btnRemoveFavorite.Text = "حذف المحدد";
            this.btnRemoveFavorite.Cursor = Cursors.Hand;
            this.btnRemoveFavorite.Click += new System.EventHandler(this.btnRemoveFavorite_Click);

            this.btnClearFavorites.BackColor = Color.FromArgb(254, 226, 226);
            this.btnClearFavorites.FlatStyle = FlatStyle.Flat;
            this.btnClearFavorites.FlatAppearance.BorderSize = 0;
            this.btnClearFavorites.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnClearFavorites.ForeColor = Color.FromArgb(185, 28, 28);
            this.btnClearFavorites.Location = new Point(199, 268);
            this.btnClearFavorites.Size = new Size(170, 36);
            this.btnClearFavorites.Text = "مسح الكل";
            this.btnClearFavorites.Cursor = Cursors.Hand;
            this.btnClearFavorites.Click += new System.EventHandler(this.btnClearFavorites_Click);

            this.lblFavoritesNote.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            this.lblFavoritesNote.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblFavoritesNote.Location = new Point(14, 312);
            this.lblFavoritesNote.Size = new Size(355, 32);
            this.lblFavoritesNote.Text = "انقر نقراً مزدوجاً على أي زوج لتحميله. تُمسح المفضلة عند تسجيل الخروج.";

            // pnlDailyRatesCard
            this.pnlDailyRatesCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.pnlDailyRatesCard.BackColor = Color.White;
            this.pnlDailyRatesCard.BorderStyle = BorderStyle.FixedSingle;
            this.pnlDailyRatesCard.Location = new Point(15, 382);
            this.pnlDailyRatesCard.Size = new Size(1020, 240);
            this.pnlDailyRatesCard.Controls.Add(this.dgvDailyRates);
            this.pnlDailyRatesCard.Controls.Add(this.lblDailyRatesTitle);

            this.lblDailyRatesTitle.Dock = DockStyle.Top;
            this.lblDailyRatesTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblDailyRatesTitle.ForeColor = Color.FromArgb(30, 41, 59);
            this.lblDailyRatesTitle.Height = 34;
            this.lblDailyRatesTitle.Padding = new Padding(10, 6, 10, 0);
            this.lblDailyRatesTitle.Text = "جدول أسعار الصرف لليوم المحدد";

            this.dgvDailyRates.AllowUserToAddRows = false;
            this.dgvDailyRates.AllowUserToDeleteRows = false;
            this.dgvDailyRates.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDailyRates.BackgroundColor = Color.White;
            this.dgvDailyRates.BorderStyle = BorderStyle.None;
            this.dgvDailyRates.Dock = DockStyle.Fill;
            this.dgvDailyRates.Font = new Font("Segoe UI", 9.5F);
            this.dgvDailyRates.ReadOnly = true;
            this.dgvDailyRates.RowHeadersVisible = false;
            this.dgvDailyRates.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // tabAnalytics
            this.tabAnalytics.BackColor = Color.FromArgb(241, 245, 249);
            this.tabAnalytics.Padding = new Padding(12);
            this.tabAnalytics.Text = "التحليل التاريخي والرسم البياني";
            this.tabAnalytics.Controls.Add(this.splitAnalytics);
            this.tabAnalytics.Controls.Add(this.pnlKpiContainer);
            this.tabAnalytics.Controls.Add(this.pnlAnalyticsFilter);

            // pnlAnalyticsFilter
            this.pnlAnalyticsFilter.BackColor = Color.White;
            this.pnlAnalyticsFilter.BorderStyle = BorderStyle.FixedSingle;
            this.pnlAnalyticsFilter.Dock = DockStyle.Top;
            this.pnlAnalyticsFilter.Height = 72;
            this.pnlAnalyticsFilter.Controls.Add(this.btnAnalyze);
            this.pnlAnalyticsFilter.Controls.Add(this.dtpEndDate);
            this.pnlAnalyticsFilter.Controls.Add(this.lblEndDate);
            this.pnlAnalyticsFilter.Controls.Add(this.dtpStartDate);
            this.pnlAnalyticsFilter.Controls.Add(this.lblStartDate);
            this.pnlAnalyticsFilter.Controls.Add(this.cmbHistTo);
            this.pnlAnalyticsFilter.Controls.Add(this.lblHistTo);
            this.pnlAnalyticsFilter.Controls.Add(this.cmbHistFrom);
            this.pnlAnalyticsFilter.Controls.Add(this.lblHistFrom);

            this.lblHistFrom.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblHistFrom.Location = new Point(14, 10);
            this.lblHistFrom.Size = new Size(150, 20);
            this.lblHistFrom.Text = "من عملة:";

            this.cmbHistFrom.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbHistFrom.Font = new Font("Segoe UI", 9.5F);
            this.cmbHistFrom.Location = new Point(14, 32);
            this.cmbHistFrom.Size = new Size(170, 26);

            this.lblHistTo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblHistTo.Location = new Point(198, 10);
            this.lblHistTo.Size = new Size(150, 20);
            this.lblHistTo.Text = "إلى عملة:";

            this.cmbHistTo.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbHistTo.Font = new Font("Segoe UI", 9.5F);
            this.cmbHistTo.Location = new Point(198, 32);
            this.cmbHistTo.Size = new Size(170, 26);

            this.lblStartDate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblStartDate.Location = new Point(384, 10);
            this.lblStartDate.Size = new Size(140, 20);
            this.lblStartDate.Text = "من تاريخ:";

            this.dtpStartDate.Format = DateTimePickerFormat.Short;
            this.dtpStartDate.Font = new Font("Segoe UI", 9.5F);
            this.dtpStartDate.Location = new Point(384, 32);
            this.dtpStartDate.Size = new Size(145, 26);

            this.lblEndDate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblEndDate.Location = new Point(544, 10);
            this.lblEndDate.Size = new Size(140, 20);
            this.lblEndDate.Text = "إلى تاريخ:";

            this.dtpEndDate.Format = DateTimePickerFormat.Short;
            this.dtpEndDate.Font = new Font("Segoe UI", 9.5F);
            this.dtpEndDate.Location = new Point(544, 32);
            this.dtpEndDate.Size = new Size(145, 26);

            this.btnAnalyze.BackColor = Color.FromArgb(13, 148, 136);
            this.btnAnalyze.FlatStyle = FlatStyle.Flat;
            this.btnAnalyze.FlatAppearance.BorderSize = 0;
            this.btnAnalyze.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnAnalyze.ForeColor = Color.White;
            this.btnAnalyze.Location = new Point(710, 20);
            this.btnAnalyze.Size = new Size(160, 38);
            this.btnAnalyze.Text = "عرض التحليل";
            this.btnAnalyze.Cursor = Cursors.Hand;
            this.btnAnalyze.Click += new System.EventHandler(this.btnAnalyze_Click);

            // pnlKpiContainer
            this.pnlKpiContainer.Dock = DockStyle.Top;
            this.pnlKpiContainer.Height = 92;
            this.pnlKpiContainer.Padding = new Padding(0, 10, 0, 10);
            this.pnlKpiContainer.Controls.Add(this.pnlKpiChange);
            this.pnlKpiContainer.Controls.Add(this.pnlKpiAvg);
            this.pnlKpiContainer.Controls.Add(this.pnlKpiMax);
            this.pnlKpiContainer.Controls.Add(this.pnlKpiMin);

            ConfigureKpiPanel(this.pnlKpiMin, this.lblKpiMinTitle, this.lblKpiMinValue, "أدنى سعر", 0);
            ConfigureKpiPanel(this.pnlKpiMax, this.lblKpiMaxTitle, this.lblKpiMaxValue, "أعلى سعر", 258);
            ConfigureKpiPanel(this.pnlKpiAvg, this.lblKpiAvgTitle, this.lblKpiAvgValue, "متوسط السعر", 516);
            ConfigureKpiPanel(this.pnlKpiChange, this.lblKpiChangeTitle, this.lblKpiChangeValue, "نسبة التغير", 774);

            // splitAnalytics
            this.splitAnalytics.Dock = DockStyle.Fill;
            this.splitAnalytics.SplitterDistance = 390;
            this.splitAnalytics.Panel1.Controls.Add(this.dgvHistory);
            this.splitAnalytics.Panel2.Controls.Add(this.chartHistory);

            this.dgvHistory.AllowUserToAddRows = false;
            this.dgvHistory.AllowUserToDeleteRows = false;
            this.dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHistory.BackgroundColor = Color.White;
            this.dgvHistory.Dock = DockStyle.Fill;
            this.dgvHistory.Font = new Font("Segoe UI", 9.5F);
            this.dgvHistory.ReadOnly = true;
            this.dgvHistory.RowHeadersVisible = false;
            this.dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            ChartArea chartArea = new ChartArea("MainArea");
            chartArea.AxisX.MajorGrid.LineColor = Color.FromArgb(226, 232, 240);
            chartArea.AxisY.MajorGrid.LineColor = Color.FromArgb(226, 232, 240);
            chartArea.AxisY.IsStartedFromZero = false;
            this.chartHistory.ChartAreas.Add(chartArea);
            this.chartHistory.BackColor = Color.White;
            this.chartHistory.Dock = DockStyle.Fill;

            // tabArchive
            this.tabArchive.BackColor = Color.FromArgb(241, 245, 249);
            this.tabArchive.Padding = new Padding(12);
            this.tabArchive.Text = "أرشيف ملفات JSON والتحقق";
            this.tabArchive.Controls.Add(this.splitArchive);
            this.tabArchive.Controls.Add(this.pnlArchiveTop);

            this.pnlArchiveTop.BackColor = Color.White;
            this.pnlArchiveTop.BorderStyle = BorderStyle.FixedSingle;
            this.pnlArchiveTop.Dock = DockStyle.Top;
            this.pnlArchiveTop.Height = 56;
            this.pnlArchiveTop.Controls.Add(this.btnRefreshArchive);
            this.pnlArchiveTop.Controls.Add(this.lblArchivePath);

            this.lblArchivePath.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblArchivePath.ForeColor = Color.FromArgb(51, 65, 85);
            this.lblArchivePath.Location = new Point(14, 16);
            this.lblArchivePath.Size = new Size(800, 24);
            this.lblArchivePath.Text = "مسار مجلد البيانات:";

            this.btnRefreshArchive.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnRefreshArchive.BackColor = Color.FromArgb(13, 148, 136);
            this.btnRefreshArchive.FlatStyle = FlatStyle.Flat;
            this.btnRefreshArchive.FlatAppearance.BorderSize = 0;
            this.btnRefreshArchive.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnRefreshArchive.ForeColor = Color.White;
            this.btnRefreshArchive.Location = new Point(850, 10);
            this.btnRefreshArchive.Size = new Size(160, 34);
            this.btnRefreshArchive.Text = "إعادة فحص الملفات";
            this.btnRefreshArchive.Cursor = Cursors.Hand;
            this.btnRefreshArchive.Click += new System.EventHandler(this.btnReloadFiles_Click);

            this.splitArchive.Dock = DockStyle.Fill;
            this.splitArchive.Orientation = Orientation.Horizontal;
            this.splitArchive.SplitterDistance = 360;
            this.splitArchive.Panel1.Controls.Add(this.dgvArchive);
            this.splitArchive.Panel2.Controls.Add(this.grpWarnings);

            this.dgvArchive.AllowUserToAddRows = false;
            this.dgvArchive.AllowUserToDeleteRows = false;
            this.dgvArchive.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvArchive.BackgroundColor = Color.White;
            this.dgvArchive.Dock = DockStyle.Fill;
            this.dgvArchive.Font = new Font("Segoe UI", 9.5F);
            this.dgvArchive.ReadOnly = true;
            this.dgvArchive.RowHeadersVisible = false;
            this.dgvArchive.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            this.grpWarnings.Dock = DockStyle.Fill;
            this.grpWarnings.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.grpWarnings.Text = "سجل التحقق والتنبيهات";
            this.grpWarnings.Controls.Add(this.lstWarnings);

            this.lstWarnings.Dock = DockStyle.Fill;
            this.lstWarnings.Font = new Font("Segoe UI", 9.5F);

            // MainForm
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.ClientSize = new Size(1065, 730);
            this.Controls.Add(this.tabMain);
            this.Controls.Add(this.pnlHeader);
            this.MinimumSize = new Size(1000, 680);
            this.Name = "MainForm";
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "نظام تحويل العملات - CurrencyConverterApp";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.FormClosing += new FormClosingEventHandler(this.MainForm_FormClosing);

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.tabMain.ResumeLayout(false);
            this.tabConverter.ResumeLayout(false);
            this.tabAnalytics.ResumeLayout(false);
            this.tabArchive.ResumeLayout(false);
            this.pnlConverterCard.ResumeLayout(false);
            this.pnlConverterCard.PerformLayout();
            this.pnlResultBox.ResumeLayout(false);
            this.pnlFavoritesCard.ResumeLayout(false);
            this.pnlDailyRatesCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDailyRates)).EndInit();
            this.pnlAnalyticsFilter.ResumeLayout(false);
            this.pnlKpiContainer.ResumeLayout(false);
            this.pnlKpiMin.ResumeLayout(false);
            this.pnlKpiMax.ResumeLayout(false);
            this.pnlKpiAvg.ResumeLayout(false);
            this.pnlKpiChange.ResumeLayout(false);
            this.splitAnalytics.Panel1.ResumeLayout(false);
            this.splitAnalytics.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitAnalytics)).EndInit();
            this.splitAnalytics.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartHistory)).EndInit();
            this.pnlArchiveTop.ResumeLayout(false);
            this.splitArchive.Panel1.ResumeLayout(false);
            this.splitArchive.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitArchive)).EndInit();
            this.splitArchive.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvArchive)).EndInit();
            this.grpWarnings.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private void ConfigureKpiPanel(Panel panel, Label titleLabel, Label valueLabel, string title, int x)
        {
            panel.BackColor = Color.White;
            panel.BorderStyle = BorderStyle.FixedSingle;
            panel.Location = new Point(x, 10);
            panel.Size = new Size(246, 72);

            titleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(100, 116, 139);
            titleLabel.Location = new Point(10, 8);
            titleLabel.Size = new Size(224, 20);
            titleLabel.Text = title;

            valueLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            valueLabel.ForeColor = Color.FromArgb(30, 41, 59);
            valueLabel.Location = new Point(10, 32);
            valueLabel.Size = new Size(224, 30);
            valueLabel.Text = "—";

            panel.Controls.Add(valueLabel);
            panel.Controls.Add(titleLabel);
        }
    }
}
