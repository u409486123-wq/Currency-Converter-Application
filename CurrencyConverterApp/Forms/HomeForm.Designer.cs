using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverterApp.Forms
{
    partial class HomeForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblWelcomeTitle;
        private Label lblWelcomeSubtitle;
        private Panel pnlInfoCard;
        private Label lblInfoText;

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
            this.lblWelcomeTitle = new Label();
            this.lblWelcomeSubtitle = new Label();
            this.pnlInfoCard = new Panel();
            this.lblInfoText = new Label();

            this.pnlInfoCard.SuspendLayout();
            this.SuspendLayout();

            this.lblWelcomeTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblWelcomeTitle.ForeColor = Color.FromArgb(30, 41, 59);
            this.lblWelcomeTitle.Location = new Point(30, 30);
            this.lblWelcomeTitle.Size = new Size(700, 40);
            this.lblWelcomeTitle.Text = "أهلاً بك في نظام تحويل العملات";

            this.lblWelcomeSubtitle.Font = new Font("Segoe UI", 11F);
            this.lblWelcomeSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblWelcomeSubtitle.Location = new Point(30, 76);
            this.lblWelcomeSubtitle.Size = new Size(700, 28);
            this.lblWelcomeSubtitle.Text = "تطبيق مكتبي لإدارة أسعار الصرف اليومية والتحويل والتحليل التاريخي دون اتصال بالإنترنت.";

            this.pnlInfoCard.BackColor = Color.White;
            this.pnlInfoCard.BorderStyle = BorderStyle.FixedSingle;
            this.pnlInfoCard.Location = new Point(30, 125);
            this.pnlInfoCard.Size = new Size(680, 240);
            this.pnlInfoCard.Controls.Add(this.lblInfoText);

            this.lblInfoText.Dock = DockStyle.Fill;
            this.lblInfoText.Font = new Font("Segoe UI", 10.5F);
            this.lblInfoText.ForeColor = Color.FromArgb(51, 65, 85);
            this.lblInfoText.Padding = new Padding(20);
            this.lblInfoText.Text =
                "أقسام النظام المتاحة من القائمة الجانبية:\n\n" +
                "• أسعار العملات: عرض نشرات الصرف اليومية واستيراد ملفات JSON.\n" +
                "• تحويل العملات: حساب التحويل بين العملات وفق أحدث نشرة أسعار.\n" +
                "• المفضلة: حفظ أزواج العملات للوصول السريع خلال الجلسة الحالية.\n" +
                "• التحليل التاريخي: عرض الرسم البياني والإحصائيات خلال فترة محددة.";

            this.BackColor = Color.FromArgb(241, 245, 249);
            this.ClientSize = new Size(780, 500);
            this.Controls.Add(this.pnlInfoCard);
            this.Controls.Add(this.lblWelcomeSubtitle);
            this.Controls.Add(this.lblWelcomeTitle);
            this.Name = "HomeForm";
            this.RightToLeft = RightToLeft.Yes;
            this.Text = "الرئيسية";

            this.pnlInfoCard.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
