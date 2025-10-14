using System;
using System.Windows.Forms;
using LibraryManagementSystem.Views.Forms; // Ensure this matches your project structure

namespace LibraryManagementSystem
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // By running the login form as the main application context,
            // the app will only close when this form is closed.
            Application.Run(new frmLogin());
        }
    }
}

