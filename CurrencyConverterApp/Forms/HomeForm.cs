using System.Windows.Forms;

namespace CurrencyConverterApp.Forms
{
    public partial class HomeForm : Form
    {
        public HomeForm(string currentUser)
        {
            InitializeComponent();
            if (!string.IsNullOrWhiteSpace(currentUser))
            {
                lblWelcomeTitle.Text = string.Format("أهلاً بك {0} في نظام تحويل العملات", currentUser);
            }
        }
    }
}
