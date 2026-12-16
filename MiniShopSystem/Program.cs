using System;
using System.Windows.Forms;

namespace MiniShopSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                IDataRepository repository = new SqliteDataRepository();
                repository.InitializeDatabase();

                Application.Run(new LoginForm(repository));
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to start MiniShopSystem:\n{ex.Message}",
                    "Startup Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}