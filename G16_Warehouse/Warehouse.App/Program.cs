namespace Warehouse.App
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            DialogResult result;
            using (LoginForm loginForm = new())
            {
                result = loginForm.ShowDialog();
            }

            if (result == DialogResult.OK)
            {
                Application.Run(new MainForm());
            }
        }
    }
}