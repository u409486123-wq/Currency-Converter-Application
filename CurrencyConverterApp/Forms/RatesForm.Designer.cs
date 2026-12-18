using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverterApp.Forms
{
    partial class RatesForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlTop;
        private Label lblDate;
        private ComboBox cmbDates;
        private Button btnImportJson;
        private Label lblStatus;
        private DataGridView dgvRates;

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
            this.pnlTop = new Panel();
            this.lblDate = new Label();
            this.cmbDates = new ComboBox();
            this.btnImportJson = new Button();
            this.lblStatus = new Label();
            this.dgvRates = new DataGridView();

            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRates)).BeginInit();
            this.SuspendLayout();

            this.pnlTop.BackColor = Color.White;
            this.pnlTop.BorderStyle = BorderStyle.FixedSingle;
            this.pnlTop.Dock = DockStyle.Top;
            this.pnlTop.Height = 68;
            this.pnlTop.Controls.Add(this.lblStatus);
            this.pnlTop.Controls.Add(this.btnImportJson);
            this.pnlTop.Controls.Add(this.cmbDates);
            this.pnlTop.Controls.Add(this.lblDate);

            this.lblDate.AutoSize = true;
            this.lblDate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblDate.Location = new Point(16, 22);
            this.lblDate.Text = "تاريخ النشرة:";

            this.cmbDates.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbDates.Font = new Font("Segoe UI", 10F);
            this.cmbDates.Location = new Point(115, 19);
            this.cmbDates.Size = new Size(165, 28);
            this.cmbDates.SelectedIndexChanged += new System.EventHandler(this.cmbDates_SelectedIndexChanged);

            this.btnImportJson.BackColor = Color.FromArgb(13, 148, 136);
            this.btnImportJson.FlatStyle = FlatStyle.Flat;
            this.btnImportJson.FlatAppearance.BorderSize = 0;
            this.btnImportJson.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnImportJson.ForeColor = Color.White;
            this.btnImportJson.Location = new Point(296, 16);
            this.btnImportJson.Size = new Size(140, 34);
            this.btnImportJson.Text = "استيراد JSON";
            this.btnImportJson.Cursor = Cursors.Hand;
            this.btnImportJson.Click += new System.EventHandler(this.btnImportJson_Click);

            this.lblStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.lblStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblStatus.ForeColor = Color.FromArgb(51, 65, 85);
            this.lblStatus.Location = new Point(455, 22);
            this.lblStatus.Size = new Size(310, 24);
            this.lblStatus.Text = "—";

            this.dgvRates.AllowUserToAddRows = false;
            this.dgvRates.AllowUserToDeleteRows = false;
            this.dgvRates.AutoGenerateColumns = false;
            this.dgvRates.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRates.BackgroundColor = Color.White;
            this.dgvRates.Dock = DockStyle.Fill;
            this.dgvRates.Font = new Font("Segoe UI", 10F);
            this.dgvRates.ReadOnly = true;
            this.dgvRates.RowHeadersVisible = false;
            this.dgvRates.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            this.BackColor = Color.FromArgb(241, 245, 249);
            this.ClientSize = new Size(780, 520);
            this.Controls.Add(this.dgvRates);
            this.Controls.Add(this.pnlTop);
            this.Name = "RatesForm";
            this.Padding = new Padding(12);
            this.RightToLeft = RightToLeft.Yes;
            this.Text = "أسعار العملات";
            this.Load += new System.EventHandler(this.RatesForm_Load);

            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRates)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
