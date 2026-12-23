using System;
using System.Windows.Forms;

namespace EDnevnik
{
    static class Program
    {
        public static string user_ime;
        public static string user_prezime;
        public static int user_uloga;

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Login());
        }
    }
}
