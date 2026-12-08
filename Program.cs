namespace Controle_Despesas
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(
                "Ngo9BigBOggjGyl/VkN+XU9HcVRAXWFPY1J0WGJYb193flFGal9WT3RfQFtiSH9Sd01mX31YdXFdQWtfVA=="
            );
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new Frm_Principal());
        }
    }
}