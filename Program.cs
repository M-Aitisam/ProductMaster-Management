using Application.DataAccess;

namespace Application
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
            DatabaseHelper.Initialize();
            System.Windows.Forms.Application.Run(new Form1());
        }
    }
}