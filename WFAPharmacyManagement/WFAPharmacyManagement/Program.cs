using System;
using System.IO;
using System.Windows.Forms;

namespace WFAPharmacyManagement
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try
            {
                // Prevent two copies from overwriting the same local accounts and orders.
                string path = Path.Combine(Application.StartupPath, "Pharmacy.lock");
                using (var file = new FileStream(path, FileMode.OpenOrCreate, FileAccess.Write,
                    FileShare.None, 1, FileOptions.DeleteOnClose))
                {
                    DataAccess.Load();
                    Application.Run(new Login());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cannot open local data. Check that another copy is not running. " + ex.Message);
            }
        }
    }
}
