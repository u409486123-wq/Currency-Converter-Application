using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverterApp.Forms
{
    partial class FavoritesForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlTop;
        private Button btnUsePair;
        private Button btnDeleteSelected;
        private Label lblHint;
        private DataGridView dgvFavorites;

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
            this.btnUsePair = new Button();
            this.btnDeleteSelected = new Button();
            this.lblHint = new Label();
            this.dgvFavorites = new DataGridView();

            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFavorites)).BeginInit();
            this.SuspendLayout();

            this.pnlTop.BackColor = Color.White;
            this.pnlTop.BorderStyle = BorderStyle.FixedSingle;
            this.pnlTop.Dock = DockStyle.Top;
            this.pnlTop.Height = 68;
            this.pnlTop.Controls.Add(this.lblHint);
            this.pnlTop.Controls.Add(this.btnDeleteSelected);
            this.pnlTop.Controls.Add(this.btnUsePair);

            this.btnUsePair.BackColor = Color.FromArgb(13, 148, 136);
            this.btnUsePair.FlatStyle = FlatStyle.Flat;
            this.btnUsePair.FlatAppearance.BorderSize = 0;
            this.btnUsePair.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnUsePair.ForeColor = Color.White;
            this.btnUsePair.Location = new Point(16, 16);
            this.btnUsePair.Size = new Size(140, 34);
            this.btnUsePair.Text = "استخدام الزوج";
            this.btnUsePair.Cursor = Cursors.Hand;
            this.btnUsePair.Click += new System.EventHandler(this.btnUsePair_Click);

            this.btnDeleteSelected.BackColor = Color.FromArgb(220, 38, 38);
            this.btnDeleteSelected.FlatStyle = FlatStyle.Flat;
            this.btnDeleteSelected.FlatAppearance.BorderSize = 0;
            this.btnDeleteSelected.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnDeleteSelected.ForeColor = Color.White;
            this.btnDeleteSelected.Location = new Point(170, 16);
            this.btnDeleteSelected.Size = new Size(130, 34);
            this.btnDeleteSelected.Text = "حذف المحدد";
            this.btnDeleteSelected.Cursor = Cursors.Hand;
            this.btnDeleteSelected.Click += new System.EventHandler(this.btnDeleteSelected_Click);

            this.lblHint.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.lblHint.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            this.lblHint.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblHint.Location = new Point(315, 22);
            this.lblHint.Size = new Size(440, 24);
            this.lblHint.Text = "انقر نقراً مزدوجاً على أي صف لفتحه في شاشة التحويل.";

            this.dgvFavorites.AllowUserToAddRows = false;
            this.dgvFavorites.AllowUserToDeleteRows = false;
            this.dgvFavorites.AutoGenerateColumns = false;
            this.dgvFavorites.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFavorites.BackgroundColor = Color.White;
            this.dgvFavorites.Dock = DockStyle.Fill;
            this.dgvFavorites.Font = new Font("Segoe UI", 10F);
            this.dgvFavorites.MultiSelect = false;
            this.dgvFavorites.ReadOnly = true;
            this.dgvFavorites.RowHeadersVisible = false;
            this.dgvFavorites.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvFavorites.CellDoubleClick += new DataGridViewCellEventHandler(this.dgvFavorites_CellDoubleClick);

            this.BackColor = Color.FromArgb(241, 245, 249);
            this.ClientSize = new Size(780, 520);
            this.Controls.Add(this.dgvFavorites);
            this.Controls.Add(this.pnlTop);
            this.Name = "FavoritesForm";
            this.Padding = new Padding(12);
            this.RightToLeft = RightToLeft.Yes;
            this.Text = "المفضلة";
            this.Load += new System.EventHandler(this.FavoritesForm_Load);

            this.pnlTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFavorites)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
