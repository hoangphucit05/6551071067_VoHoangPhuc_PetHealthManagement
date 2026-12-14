using PetHealthManagement.Data;
using PetHealthManagement.Forms.SystemForms;

namespace PetHealthManagement
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            SqliteDb.Initialize();

            while (true)
            {
                using var loginForm = new frmLogin();
                if (loginForm.ShowDialog() != DialogResult.OK)
                {
                    break;
                }

                using var mainForm = new frmMain();
                Application.Run(mainForm);

                if (!mainForm.IsLoggedOut)
                {
                    break;
                }
            }
        }
    }
}
