using Microsoft.Data.SqlClient;
using MilitaryAirfieldApp.Data;
using MilitaryAirfieldApp.Models;

namespace MilitaryAirfieldApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}
