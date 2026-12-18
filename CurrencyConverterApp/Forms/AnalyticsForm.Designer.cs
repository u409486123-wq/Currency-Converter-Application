using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CurrencyConverterApp.Forms
{
    partial class AnalyticsForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlFilter;
        private Label lblCurrency;
        private ComboBox cmbCurrency;
        private Label lblFromDate;
        private DateTimePicker dtpFrom;
        private Label lblToDate;
        private DateTimePicker dtpTo;
        private Button btnShowChart;
        private Panel pnlStats;
        private Label lblDays;
        private Label lblMin;
        private Label lblMax;
        private Label lblAvg;
        private Chart chartRates;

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
            this.pnlFilter = new Panel();
            this.lblCurrency = new Label();
            this.cmbCurrency = new ComboBox();
            this.lblFromDate = new Label();
            this.dtpFrom = new DateTimePicker();
            this.lblToDate = new Label();
            this.dtpTo = new DateTimePicker();
            this.btnShowChart = new Button();
            this.pnlStats = new Panel();
            this.lblDays = new Label();
            this.lblMin = new Label();
            this.lblMax = new Label();
            this.lblAvg = new Label();
            this.chartRates = new Chart();

            this.pnlFilter.SuspendLayout();
            this.pnlStats.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartRates)).BeginInit();
            this.SuspendLayout();

            this.pnlFilter.BackColor = Color.White;
            this.pnlFilter.BorderStyle = BorderStyle.FixedSingle;
            this.pnlFilter.Dock = DockStyle.Top;
            this.pnlFilter.Height = 74;
            this.pnlFilter.Controls.Add(this.btnShowChart);
            this.pnlFilter.Controls.Add(this.dtpTo);
            this.pnlFilter.Controls.Add(this.lblToDate);
            this.pnlFilter.Controls.Add(this.dtpFrom);
            this.pnlFilter.Controls.Add(this.lblFromDate);
            this.pnlFilter.Controls.Add(this.cmbCurrency);
            this.pnlFilter.Controls.Add(this.lblCurrency);

            this.lblCurrency.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblCurrency.Location = new Point(14, 10);
            this.lblCurrency.Size = new Size(180, 20);
            this.lblCurrency.Text = "العملة:";

            this.cmbCurrency.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbCurrency.Font = new Font("Segoe UI", 9.5F);
            this.cmbCurrency.Location = new Point(14, 34);
            this.cmbCurrency.Size = new Size(195, 26);

            this.lblFromDate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblFromDate.Location = new Point(225, 10);
            this.lblFromDate.Size = new Size(140, 20);
            this.lblFromDate.Text = "من تاريخ:";

            this.dtpFrom.Format = DateTimePickerFormat.Short;
            this.dtpFrom.Font = new Font("Segoe UI", 9.5F);
            this.dtpFrom.Location = new Point(225, 34);
            this.dtpFrom.Size = new Size(145, 26);

            this.lblToDate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblToDate.Location = new Point(386, 10);
            this.lblToDate.Size = new Size(140, 20);
            this.lblToDate.Text = "إلى تاريخ:";

            this.dtpTo.Format = DateTimePickerFormat.Short;
            this.dtpTo.Font = new Font("Segoe UI", 9.5F);
            this.dtpTo.Location = new Point(386, 34);
            this.dtpTo.Size = new Size(145, 26);

            this.btnShowChart.BackColor = Color.FromArgb(13, 148, 136);
            this.btnShowChart.FlatStyle = FlatStyle.Flat;
            this.btnShowChart.FlatAppearance.BorderSize = 0;
            this.btnShowChart.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnShowChart.ForeColor = Color.White;
            this.btnShowChart.Location = new Point(550, 22);
            this.btnShowChart.Size = new Size(165, 36);
            this.btnShowChart.Text = "عرض الرسم";
            this.btnShowChart.Cursor = Cursors.Hand;
            this.btnShowChart.Click += new System.EventHandler(this.btnShowChart_Click);

            this.pnlStats.BackColor = Color.White;
            this.pnlStats.BorderStyle = BorderStyle.FixedSingle;
            this.pnlStats.Dock = DockStyle.Top;
            this.pnlStats.Height = 52;
            this.pnlStats.Controls.Add(this.lblAvg);
            this.pnlStats.Controls.Add(this.lblMax);
            this.pnlStats.Controls.Add(this.lblMin);
            this.pnlStats.Controls.Add(this.lblDays);

            ConfigureStatLabel(this.lblDays, "عدد الأيام: —", 14);
            ConfigureStatLabel(this.lblMin, "أدنى سعر: —", 190);
            ConfigureStatLabel(this.lblMax, "أعلى سعر: —", 380);
            ConfigureStatLabel(this.lblAvg, "المتوسط: —", 570);

            ChartArea area = new ChartArea("MainArea");
            area.AxisX.Title = "التاريخ";
            area.AxisY.Title = "وحدات العملة لكل دولار";
            area.AxisY.IsStartedFromZero = false;
            area.AxisX.MajorGrid.LineColor = Color.FromArgb(226, 232, 240);
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(226, 232, 240);
            this.chartRates.ChartAreas.Add(area);
            this.chartRates.BackColor = Color.White;
            this.chartRates.Dock = DockStyle.Fill;

            this.BackColor = Color.FromArgb(241, 245, 249);
            this.ClientSize = new Size(780, 520);
            this.Controls.Add(this.chartRates);
            this.Controls.Add(this.pnlStats);
            this.Controls.Add(this.pnlFilter);
            this.Name = "AnalyticsForm";
            this.Padding = new Padding(12);
            this.RightToLeft = RightToLeft.Yes;
            this.Text = "التحليل التاريخي";
            this.Load += new System.EventHandler(this.AnalyticsForm_Load);

            this.pnlFilter.ResumeLayout(false);
            this.pnlStats.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartRates)).EndInit();
            this.ResumeLayout(false);
        }

        private void ConfigureStatLabel(Label lbl, string text, int x)
        {
            lbl.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lbl.ForeColor = Color.FromArgb(30, 41, 59);
            lbl.Location = new Point(x, 14);
            lbl.Size = new Size(175, 24);
            lbl.Text = text;
        }
    }
}
