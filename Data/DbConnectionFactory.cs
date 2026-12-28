using Microsoft.Data.SqlClient;

namespace MilitaryAirfieldApp.Data
{
    public static class DbConnectionFactory
    {
        //  Строка подключения базы данных
        //если имя сервера .\SQLEXPRESS, строка подключения будет выглядеть так:
        //private static readonly string ConnectionString = @"Server=.\SQLEXPRESS;Database=MilitaryAirfieldDb;Integrated Security=True;TrustServerCertificate=True;";
        //если используется LocalDB, то:
        private static readonly string ConnectionString = @"Server=(localdb)\MSSQLLocalDB;Database=MilitaryAirfieldDb;Integrated Security=True;TrustServerCertificate=True;";

        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
