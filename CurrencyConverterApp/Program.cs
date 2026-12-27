using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CurrencyConverterApp
{
    /*internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new From1());
            Application.Run(new LoginForm());
        }
    }*/

    namespace CurrencyConverterApp
    {
        internal static class Program
        {
            [STAThread]
            static void Main()
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                while (true)
                {
                    using (var login = new LoginForm())
                    {
                        if (login.ShowDialog() != DialogResult.OK)
                            break;
                    }

                    using (var mainForm = new From1())
                    {
                        mainForm.ShowDialog();
                        if (mainForm.DialogResult != DialogResult.Retry)
                            break;
                    }
                }
            }
        }
    }
}
