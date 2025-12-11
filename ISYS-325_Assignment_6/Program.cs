namespace ISYS_325_Assignment_6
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
            PersonContext dbContext = new PersonContext();
            //If using PersonContext, pass in the PersonContext
            //If using PersonList, dont pass in the PersonContext
            IPersonDataSource dataSource = new PersonContextDataSource(dbContext);
            Application.Run(new MainForm(dbContext, dataSource));
        }
    }
}