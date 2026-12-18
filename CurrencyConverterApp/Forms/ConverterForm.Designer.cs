using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverterApp.Forms
{
    partial class ConverterForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlCard;
        private Label lblTitle;
        private Label lblLatestDate;
        private Label lblAmount;
        private TextBox txtAmount;
        private Label lblFrom;
        private ComboBox cmbFrom;
        private Button btnSwap;
        private Label lblTo;
        private ComboBox cmbTo;
        private Label lblResult;
        private TextBox txtResult;
        private Label lblUnitRate;
        private Button btnConvert;
        private Button btnAddFavorite;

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
            this.pnlCard = new Panel();
            this.lblTitle = new Label();
            this.lblLatestDate = new Label();
            this.lblAmount = new Label();
            this.txtAmount = new TextBox();
            this.lblFrom = new Label();
            this.cmbFrom = new ComboBox();
            this.btnSwap = new Button();
            this.lblTo = new Label();
            this.cmbTo = new ComboBox();
            this.lblResult = new Label();
            this.txtResult = new TextBox();
            this.lblUnitRate = new Label();
            this.btnConvert = new Button();
            this.btnAddFavorite = new Button();

            this.pnlCard.SuspendLayout();
            this.SuspendLayout();

            this.pnlCard.BackColor = Color.White;
            this.pnlCard.BorderStyle = BorderStyle.FixedSingle;
            this.pnlCard.Location = new Point(24, 24);
            this.pnlCard.Size = new Size(640, 390);
            this.pnlCard.Controls.Add(this.btnAddFavorite);
            this.pnlCard.Controls.Add(this.btnConvert);
            this.pnlCard.Controls.Add(this.lblUnitRate);
            this.pnlCard.Controls.Add(this.txtResult);
            this.pnlCard.Controls.Add(this.lblResult);
            this.pnlCard.Controls.Add(this.cmbTo);
            this.pnlCard.Controls.Add(this.lblTo);
            this.pnlCard.Controls.Add(this.btnSwap);
            this.pnlCard.Controls.Add(this.cmbFrom);
            this.pnlCard.Controls.Add(this.lblFrom);
            this.pnlCard.Controls.Add(this.txtAmount);
            this.pnlCard.Controls.Add(this.lblAmount);
            this.pnlCard.Controls.Add(this.lblLatestDate);
            this.pnlCard.Controls.Add(this.lblTitle);

            this.lblTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            this.lblTitle.Location = new Point(20, 16);
            this.lblTitle.Size = new Size(300, 30);
            this.lblTitle.Text = "حاسبة تحويل العملات";

            this.lblLatestDate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblLatestDate.ForeColor = Color.FromArgb(13, 148, 136);
            this.lblLatestDate.Location = new Point(350, 22);
            this.lblLatestDate.Size = new Size(265, 24);
            this.lblLatestDate.Text = "تاريخ الأسعار: —";
            this.lblLatestDate.TextAlign = ContentAlignment.MiddleLeft;

            this.lblAmount.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblAmount.Location = new Point(20, 65);
            this.lblAmount.Size = new Size(280, 22);
            this.lblAmount.Text = "المبلغ:";

            this.txtAmount.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.txtAmount.Location = new Point(20, 90);
            this.txtAmount.Size = new Size(280, 30);
            this.txtAmount.Text = "1";
            this.txtAmount.TextChanged += new System.EventHandler(this.InputChanged);

            this.lblResult.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblResult.Location = new Point(335, 65);
            this.lblResult.Size = new Size(280, 22);
            this.lblResult.Text = "الناتج:";

            this.txtResult.BackColor = Color.FromArgb(240, 253, 250);
            this.txtResult.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.txtResult.ForeColor = Color.FromArgb(15, 118, 110);
            this.txtResult.Location = new Point(335, 90);
            this.txtResult.ReadOnly = true;
            this.txtResult.Size = new Size(280, 30);

            this.lblFrom.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblFrom.Location = new Point(20, 140);
            this.lblFrom.Size = new Size(255, 22);
            this.lblFrom.Text = "من عملة:";

            this.cmbFrom.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbFrom.Font = new Font("Segoe UI", 10F);
            this.cmbFrom.Location = new Point(20, 165);
            this.cmbFrom.Size = new Size(255, 28);
            this.cmbFrom.SelectedIndexChanged += new System.EventHandler(this.InputChanged);

            this.btnSwap.BackColor = Color.FromArgb(226, 232, 240);
            this.btnSwap.FlatStyle = FlatStyle.Flat;
            this.btnSwap.FlatAppearance.BorderSize = 0;
            this.btnSwap.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnSwap.Location = new Point(290, 163);
            this.btnSwap.Size = new Size(55, 32);
            this.btnSwap.Text = "تبديل";
            this.btnSwap.Cursor = Cursors.Hand;
            this.btnSwap.Click += new System.EventHandler(this.btnSwap_Click);

            this.lblTo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblTo.Location = new Point(360, 140);
            this.lblTo.Size = new Size(255, 22);
            this.lblTo.Text = "إلى عملة:";

            this.cmbTo.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbTo.Font = new Font("Segoe UI", 10F);
            this.cmbTo.Location = new Point(360, 165);
            this.cmbTo.Size = new Size(255, 28);
            this.cmbTo.SelectedIndexChanged += new System.EventHandler(this.InputChanged);

            this.lblUnitRate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblUnitRate.ForeColor = Color.FromArgb(51, 65, 85);
            this.lblUnitRate.Location = new Point(20, 220);
            this.lblUnitRate.Size = new Size(595, 28);
            this.lblUnitRate.Text = "—";

            this.btnConvert.BackColor = Color.FromArgb(13, 148, 136);
            this.btnConvert.FlatStyle = FlatStyle.Flat;
            this.btnConvert.FlatAppearance.BorderSize = 0;
            this.btnConvert.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnConvert.ForeColor = Color.White;
            this.btnConvert.Location = new Point(20, 275);
            this.btnConvert.Size = new Size(280, 42);
            this.btnConvert.Text = "تحويل";
            this.btnConvert.Cursor = Cursors.Hand;
            this.btnConvert.Click += new System.EventHandler(this.btnConvert_Click);

            this.btnAddFavorite.BackColor = Color.FromArgb(217, 119, 6);
            this.btnAddFavorite.FlatStyle = FlatStyle.Flat;
            this.btnAddFavorite.FlatAppearance.BorderSize = 0;
            this.btnAddFavorite.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnAddFavorite.ForeColor = Color.White;
            this.btnAddFavorite.Location = new Point(335, 275);
            this.btnAddFavorite.Size = new Size(280, 42);
            this.btnAddFavorite.Text = "إضافة للمفضلة";
            this.btnAddFavorite.Cursor = Cursors.Hand;
            this.btnAddFavorite.Click += new System.EventHandler(this.btnAddFavorite_Click);

            this.BackColor = Color.FromArgb(241, 245, 249);
            this.ClientSize = new Size(780, 500);
            this.Controls.Add(this.pnlCard);
            this.Name = "ConverterForm";
            this.RightToLeft = RightToLeft.Yes;
            this.Text = "تحويل العملات";
            this.Load += new System.EventHandler(this.ConverterForm_Load);

            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
