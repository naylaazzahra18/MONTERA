
using System;
using System.Windows.Forms;
using PROJEKKKK_PBOO.Services;
using PROJEKKKK_PBOO.View;

namespace PROJEKKKK_PBOO
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                PostgresDatabase.EnsureInitialized();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Koneksi PostgreSQL gagal. Pastikan database montera sudah dibuat dan connection string sudah benar.\n\n" + ex.Message,
                    "Database Tidak Terhubung",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            Application.Run(new Login());
        }
    }
}
