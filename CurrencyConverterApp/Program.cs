using System;
using System.Windows.Forms;
using CurrencyConverterApp.Forms;

namespace CurrencyConverterApp
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // حلقة تسمح بتسجيل الدخول، وإذا ضغط المستخدم تسجيل الخروج تعود لشاشة الدخول مرة أخرى
            while (true)
            {
                using (LoginForm login = new LoginForm())
                {
                    if (login.ShowDialog() == DialogResult.OK)
                    {
                        using (MainForm main = new MainForm())
                        {
                            DialogResult result = main.ShowDialog();
                            // إذا أغلق المستخدم النافذة من علامة X يخرج من البرنامج، وإذا ضغط تسجيل الخروج يعيد الحلقة
                            if (result != DialogResult.Retry)
                                break;
                        }
                    }
                    else
                    {
                        // إذا أغلق شاشة الدخول دون نجاح ينهي البرنامج كما طلب في صفحة 2
                        break;
                    }
                }
            }
        }
    }
}
