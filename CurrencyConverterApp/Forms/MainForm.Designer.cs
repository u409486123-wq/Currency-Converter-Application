using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverterApp.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlSidebar;
        private Button btnMenu;
        private Button btnHome;
        private Button btnRates;
        private Button btnConverter;
        private Button btnFavorites;
        private Button btnAnalytics;
        private Button btnLogout;
        private Panel pnlTopBar;
        private Label lblPageTitle;
        private Label lblUser;
        private Panel pnlContent;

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
            this.pnlSidebar = new Panel();
            this.btnMenu = new Button();
            this.btnHome = new Button();
            this.btnRates = new Button();
            this.btnConverter = new Button();
            this.btnFavorites = new Button();
            this.btnAnalytics = new Button();
            this.btnLogout = new Button();
            this.pnlTopBar = new Panel();
            this.lblPageTitle = new Label();
            this.lblUser = new Label();
            this.pnlContent = new Panel();

            this.pnlSidebar.SuspendLayout();
            this.pnlTopBar.SuspendLayout();
            this.SuspendLayout();

            // pnlSidebar (Right-docked in RTL)
            this.pnlSidebar.BackColor = Color.FromArgb(30, 41, 59);
            this.pnlSidebar.Dock = DockStyle.Left;
            this.pnlSidebar.Width = 210;
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.Controls.Add(this.btnAnalytics);
            this.pnlSidebar.Controls.Add(this.btnFavorites);
            this.pnlSidebar.Controls.Add(this.btnConverter);
            this.pnlSidebar.Controls.Add(this.btnRates);
            this.pnlSidebar.Controls.Add(this.btnHome);
            this.pnlSidebar.Controls.Add(this.btnMenu);

            ConfigureNavButton(this.btnMenu, "القائمة", Color.FromArgb(15, 23, 42));
            this.btnMenu.Click += new System.EventHandler(this.btnMenu_Click);

            ConfigureNavButton(this.btnHome, "الرئيسية", Color.FromArgb(30, 41, 59));
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);

            ConfigureNavButton(this.btnRates, "أسعار العملات", Color.FromArgb(30, 41, 59));
            this.btnRates.Click += new System.EventHandler(this.btnRates_Click);

            ConfigureNavButton(this.btnConverter, "تحويل العملات", Color.FromArgb(30, 41, 59));
            this.btnConverter.Click += new System.EventHandler(this.btnConverter_Click);

            ConfigureNavButton(this.btnFavorites, "المفضلة", Color.FromArgb(30, 41, 59));
            this.btnFavorites.Click += new System.EventHandler(this.btnFavorites_Click);

            ConfigureNavButton(this.btnAnalytics, "التحليل التاريخي", Color.FromArgb(30, 41, 59));
            this.btnAnalytics.Click += new System.EventHandler(this.btnAnalytics_Click);

            ConfigureNavButton(this.btnLogout, "تسجيل الخروج", Color.FromArgb(185, 28, 28));
            this.btnLogout.Dock = DockStyle.Bottom;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            // pnlTopBar
            this.pnlTopBar.BackColor = Color.White;
            this.pnlTopBar.Dock = DockStyle.Top;
            this.pnlTopBar.Height = 54;
            this.pnlTopBar.BorderStyle = BorderStyle.FixedSingle;
            this.pnlTopBar.Controls.Add(this.lblUser);
            this.pnlTopBar.Controls.Add(this.lblPageTitle);

            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblPageTitle.ForeColor = Color.FromArgb(30, 41, 59);
            this.lblPageTitle.Location = new Point(16, 13);
            this.lblPageTitle.Text = "الرئيسية";

            this.lblUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblUser.AutoSize = true;
            this.lblUser.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblUser.ForeColor = Color.FromArgb(13, 148, 136);
            this.lblUser.Location = new Point(650, 17);
            this.lblUser.Text = "المستخدم: Admin";

            // pnlContent
            this.pnlContent.BackColor = Color.FromArgb(241, 245, 249);
            this.pnlContent.Dock = DockStyle.Fill;

            // MainForm
            this.ClientSize = new Size(1020, 660);
            this.MinimumSize = new Size(920, 600);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlTopBar);
            this.Controls.Add(this.pnlSidebar);
            this.Name = "MainForm";
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "نظام تحويل العملات";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.FormClosing += new FormClosingEventHandler(this.MainForm_FormClosing);

            this.pnlSidebar.ResumeLayout(false);
            this.pnlTopBar.ResumeLayout(false);
            this.pnlTopBar.PerformLayout();
            this.ResumeLayout(false);
        }

        private void ConfigureNavButton(Button btn, string text, Color backColor)
        {
            btn.BackColor = backColor;
            btn.Dock = DockStyle.Top;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btn.ForeColor = Color.White;
            btn.Height = 48;
            btn.Padding = new Padding(14, 0, 14, 0);
            btn.Text = text;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Cursor = Cursors.Hand;
        }
    }
}
