using System;
using System.Windows.Forms;
using CurrencyConverterApp.Forms;
using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.ThreadException += (sender, args) =>
            {
                MessageBox.Show(
                    string.Format("حدث خطأ غير متوقع:\n{0}", args.Exception.Message),
                    "خطأ في النظام",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            };

            while (true)
            {
                using (LoginForm loginForm = new LoginForm())
                {
                    if (loginForm.ShowDialog() != DialogResult.OK)
                    {
                        break;
                    }

                    // تهيئة الخدمات عبر الواجهات البرمجية (Polymorphism & Dependency Injection)
                    IRateRepository rateRepository = new JsonRateRepository();
                    IConverterService converterService = new CurrencyConverterService(rateRepository);
                    IFavoritesService favoritesService = new InMemoryFavoritesService();
                    IAnalyticsService analyticsService = new RateAnalyticsService(rateRepository);

                    using (MainForm mainForm = new MainForm(
                        rateRepository,
                        converterService,
                        favoritesService,
                        analyticsService,
                        loginForm.AuthenticatedUser))
                    {
                        Application.Run(mainForm);
                        if (!mainForm.IsLoggingOut)
                        {
                            break;
                        }
                    }
                }
            }
        }
    }
}
