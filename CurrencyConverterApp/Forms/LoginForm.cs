using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace CurrencyConverterApp.Forms
{
    /// <summary>
    /// نافذة تسجيل الدخول باللغة العربية مع دعم RTL.
    /// </summary>
    public partial class LoginForm : Form
    {
        private static readonly Dictionary<string, string> DemoUsers =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "admin", "1234" },
                { "user", "1234" }
            };

        public string AuthenticatedUser { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "يرجى إدخال اسم المستخدم وكلمة المرور.",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string expectedPassword;
            if (DemoUsers.TryGetValue(username, out expectedPassword) && expectedPassword == password)
            {
                AuthenticatedUser = username;
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show(
                    "اسم المستخدم أو كلمة المرور غير صحيحة.\nيمكنك استخدام admin / 1234.",
                    "فشل تسجيل الدخول",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                txtPassword.SelectAll();
                txtPassword.Focus();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
