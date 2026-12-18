using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverterApp.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlHeader;
        private Label lblAppTitle;
        private Label lblAppSubtitle;
        private Panel pnlCard;
        private Label lblLoginHeader;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblHint;
        private Button btnLogin;
        private Button btnExit;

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
            this.lblAppTitle = new Label();
            this.lblAppSubtitle = new Label();
            this.pnlCard = new Panel();
            this.lblLoginHeader = new Label();
            this.lblUsername = new Label();
            this.txtUsername = new TextBox();
            this.lblPassword = new Label();
            this.txtPassword = new TextBox();
            this.lblHint = new Label();
            this.btnLogin = new Button();
            this.btnExit = new Button();

            this.pnlHeader.SuspendLayout();
            this.pnlCard.SuspendLayout();
            this.SuspendLayout();

            // pnlHeader
            this.pnlHeader.BackColor = Color.FromArgb(30, 41, 59);
            this.pnlHeader.Dock = DockStyle.Top;
            this.pnlHeader.Height = 95;
            this.pnlHeader.Controls.Add(this.lblAppSubtitle);
            this.pnlHeader.Controls.Add(this.lblAppTitle);

            // lblAppTitle
            this.lblAppTitle.AutoSize = false;
            this.lblAppTitle.Dock = DockStyle.Top;
            this.lblAppTitle.Height = 52;
            this.lblAppTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblAppTitle.ForeColor = Color.White;
            this.lblAppTitle.Text = "نظام تحويل العملات";
            this.lblAppTitle.TextAlign = ContentAlignment.BottomCenter;

            // lblAppSubtitle
            this.lblAppSubtitle.AutoSize = false;
            this.lblAppSubtitle.Dock = DockStyle.Fill;
            this.lblAppSubtitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.lblAppSubtitle.ForeColor = Color.FromArgb(203, 213, 225);
            this.lblAppSubtitle.Text = "تطبيق مكتبي دون اتصال بالإنترنت - مشروع البرمجة المرئية";
            this.lblAppSubtitle.TextAlign = ContentAlignment.TopCenter;

            // pnlCard
            this.pnlCard.BackColor = Color.White;
            this.pnlCard.BorderStyle = BorderStyle.FixedSingle;
            this.pnlCard.Location = new Point(35, 118);
            this.pnlCard.Size = new Size(370, 275);
            this.pnlCard.Controls.Add(this.btnExit);
            this.pnlCard.Controls.Add(this.btnLogin);
            this.pnlCard.Controls.Add(this.lblHint);
            this.pnlCard.Controls.Add(this.txtPassword);
            this.pnlCard.Controls.Add(this.lblPassword);
            this.pnlCard.Controls.Add(this.txtUsername);
            this.pnlCard.Controls.Add(this.lblUsername);
            this.pnlCard.Controls.Add(this.lblLoginHeader);

            // lblLoginHeader
            this.lblLoginHeader.Location = new Point(20, 16);
            this.lblLoginHeader.Size = new Size(330, 30);
            this.lblLoginHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblLoginHeader.ForeColor = Color.FromArgb(30, 41, 59);
            this.lblLoginHeader.Text = "تسجيل الدخول إلى الجلسة";
            this.lblLoginHeader.TextAlign = ContentAlignment.MiddleCenter;

            // lblUsername
            this.lblUsername.Location = new Point(25, 58);
            this.lblUsername.Size = new Size(320, 22);
            this.lblUsername.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblUsername.ForeColor = Color.FromArgb(51, 65, 85);
            this.lblUsername.Text = "اسم المستخدم:";

            // txtUsername
            this.txtUsername.Location = new Point(25, 83);
            this.txtUsername.Size = new Size(320, 28);
            this.txtUsername.Font = new Font("Segoe UI", 10.5F);
            this.txtUsername.Text = "admin";

            // lblPassword
            this.lblPassword.Location = new Point(25, 120);
            this.lblPassword.Size = new Size(320, 22);
            this.lblPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblPassword.ForeColor = Color.FromArgb(51, 65, 85);
            this.lblPassword.Text = "كلمة المرور:";

            // txtPassword
            this.txtPassword.Location = new Point(25, 145);
            this.txtPassword.Size = new Size(320, 28);
            this.txtPassword.Font = new Font("Segoe UI", 10.5F);
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.Text = "1234";

            // lblHint
            this.lblHint.Location = new Point(25, 180);
            this.lblHint.Size = new Size(320, 22);
            this.lblHint.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            this.lblHint.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblHint.Text = "بيانات التجربة الافتراضية: admin / 1234";
            this.lblHint.TextAlign = ContentAlignment.MiddleCenter;

            // btnLogin
            this.btnLogin.BackColor = Color.FromArgb(13, 148, 136);
            this.btnLogin.FlatStyle = FlatStyle.Flat;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnLogin.ForeColor = Color.White;
            this.btnLogin.Location = new Point(25, 214);
            this.btnLogin.Size = new Size(205, 40);
            this.btnLogin.Text = "دخول";
            this.btnLogin.Cursor = Cursors.Hand;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);

            // btnExit
            this.btnExit.BackColor = Color.FromArgb(226, 232, 240);
            this.btnExit.FlatStyle = FlatStyle.Flat;
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnExit.ForeColor = Color.FromArgb(51, 65, 85);
            this.btnExit.Location = new Point(240, 214);
            this.btnExit.Size = new Size(105, 40);
            this.btnExit.Text = "إغلاق";
            this.btnExit.Cursor = Cursors.Hand;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);

            // LoginForm
            this.AcceptButton = this.btnLogin;
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.ClientSize = new Size(440, 420);
            this.Controls.Add(this.pnlCard);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LoginForm";
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "تسجيل الدخول - نظام تحويل العملات";

            this.pnlHeader.ResumeLayout(false);
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
