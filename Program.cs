using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using CRUDWinFormsMVP.Views;
using CRUDWinFormsMVP.Presenters;
using CRUDWinFormsMVP.Models;
using CRUDWinFormsMVP._Repositories;



namespace CRUDWinFormsMVP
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
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            ApplicationConfiguration.Initialize();

            string sqlConnectionString = "Data Source=ACER\\SQLSERVER;Initial Catalog=VeterinaryDb;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";
            IMainView view = new MainView();
            new MainPresenter(view, sqlConnectionString);
            Application.Run((Form)view);
        }
    }
}