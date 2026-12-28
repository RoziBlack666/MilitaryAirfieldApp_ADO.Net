using Microsoft.Data.SqlClient;
using MilitaryAirfieldApp.Data;
using MilitaryAirfieldApp.Models;
using System.Data;

namespace MilitaryAirfieldApp.Repositories
{
    public class AircraftRepository
    {
        public List<Aircraft> GetAll()
        {
            var aircrafts = new List<Aircraft>();

            using var connection = DbConnectionFactory.CreateConnection();
            using var command = new SqlCommand(
                """
                SELECT AircraftID, AircraftNumber, AircraftModel, TakeoffWeight, MaxSpeed
                FROM Aircraft
                ORDER BY AircraftID;
                """, connection);

            connection.Open();

            using var reader = command.ExecuteReader();

            while (reader.Read()) 
            {
                aircrafts.Add(new Aircraft
                {
                    AircraftID = reader.GetInt32(0),
                    AircraftNumber = reader.GetString(1),
                    AircraftModel = reader.GetString(2),
                    TakeoffWeight = reader.GetDecimal(3),
                    MaxSpeed = reader.GetInt32(4)
                });
            }          

            return aircrafts;
        }
        public List<Aircraft> GetAllOrderByNumber()
        {
            var aircrafts = new List<Aircraft>();

            using var connection = DbConnectionFactory.CreateConnection();
            using var command = new SqlCommand(
                """
                SELECT AircraftID, AircraftNumber, AircraftModel, TakeoffWeight, MaxSpeed
                FROM Aircraft
                ORDER BY AircraftNumber;
                """, connection);

            connection.Open();

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                aircrafts.Add(new Aircraft
                {
                    AircraftID = reader.GetInt32(0),
                    AircraftNumber = reader.GetString(1),
                    AircraftModel = reader.GetString(2),
                    TakeoffWeight = reader.GetDecimal(3),
                    MaxSpeed = reader.GetInt32(4)
                });
            }

            return aircrafts;
        }
        public List<Aircraft> GetAllOrderByModel()
        {
            var aircrafts = new List<Aircraft>();

            using var connection = DbConnectionFactory.CreateConnection();
            using var command = new SqlCommand(
                """
                SELECT AircraftID, AircraftNumber, AircraftModel, TakeoffWeight, MaxSpeed
                FROM Aircraft
                ORDER BY AircraftModel;
                """, connection);

            connection.Open();

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                aircrafts.Add(new Aircraft
                {
                    AircraftID = reader.GetInt32(0),
                    AircraftNumber = reader.GetString(1),
                    AircraftModel = reader.GetString(2),
                    TakeoffWeight = reader.GetDecimal(3),
                    MaxSpeed = reader.GetInt32(4)
                });
            }

            return aircrafts;
        }
        public List<Aircraft> GetAllOrderByTakeOffWeight()
        {
            var aircrafts = new List<Aircraft>();

            using var connection = DbConnectionFactory.CreateConnection();
            using var command = new SqlCommand(
                """
                SELECT AircraftID, AircraftNumber, AircraftModel, TakeoffWeight, MaxSpeed
                FROM Aircraft
                ORDER BY TakeoffWeight;
                """, connection);

            connection.Open();

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                aircrafts.Add(new Aircraft
                {
                    AircraftID = reader.GetInt32(0),
                    AircraftNumber = reader.GetString(1),
                    AircraftModel = reader.GetString(2),
                    TakeoffWeight = reader.GetDecimal(3),
                    MaxSpeed = reader.GetInt32(4)
                });
            }

            return aircrafts;
        }
        public List<Aircraft> GetAllOrderByMsxSpeed()
        {
            var aircrafts = new List<Aircraft>();

            using var connection = DbConnectionFactory.CreateConnection();
            using var command = new SqlCommand(
                """
                SELECT AircraftID, AircraftNumber, AircraftModel, TakeoffWeight, MaxSpeed
                FROM Aircraft
                ORDER BY MaxSpeed;
                """, connection);

            connection.Open();

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                aircrafts.Add(new Aircraft
                {
                    AircraftID = reader.GetInt32(0),
                    AircraftNumber = reader.GetString(1),
                    AircraftModel = reader.GetString(2),
                    TakeoffWeight = reader.GetDecimal(3),
                    MaxSpeed = reader.GetInt32(4)
                });
            }

            return aircrafts;
        }

        public void Add(Aircraft aircraft)
        {
            if (aircraft == null)
                throw new ArgumentNullException(nameof(aircraft));

            using var connection = DbConnectionFactory.CreateConnection();

            using var command = new SqlCommand(
                """
                INSERT INTO Aircraft (AircraftNumber, AircraftModel, TakeoffWeight, MaxSpeed)
                VALUES (@AircraftNumber, @AircraftModel, @TakeoffWeight, @MaxSpeed);
                SELECT CAST(SCOPE_IDENTITY() AS INT);
                """, connection);

            AddParameters(command, aircraft);

            connection.Open();
            command.ExecuteNonQuery();
        }
        public void Update(Aircraft aircraft)
        {
            if (aircraft == null)
                throw new ArgumentNullException(nameof(aircraft));

            using var connection = DbConnectionFactory.CreateConnection();

            using var command = new SqlCommand(
                """
                UPDATE Aircraft
                SET AircraftNumber = @AircraftNumber,
                    AircraftModel = @AircraftModel,
                    TakeoffWeight = @TakeoffWeight,
                    MaxSpeed = @MaxSpeed
                WHERE AircraftID = @AircraftID;
                """, connection);

            AddParameters(command, aircraft);

            connection.Open();
            command.ExecuteNonQuery();
        }
        public void Delete(int id)
        {
            using var connection = DbConnectionFactory.CreateConnection();

            using var command = new SqlCommand("DELETE FROM Aircraft WHERE AircraftID = @AircraftID", connection);
            command.Parameters.Add("@AircraftID", SqlDbType.Int).Value = id;

            connection.Open();
            command.ExecuteNonQuery();
        }


        public List<Aircraft> GetAircraftByFlightHours(decimal hours)
        {
            var aircraft = new List<Aircraft>();

            using var connection = DbConnectionFactory.CreateConnection();
            using var command = new SqlCommand("GetAircraftByFlightHours", connection);

            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@MinimumHours", SqlDbType.Decimal, 8).Value = hours;

            connection.Open();

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                aircraft.Add(new Aircraft
                {
                    AircraftNumber = reader.GetString(reader.GetOrdinal("AircraftNumber")),
                    AircraftModel = reader.GetString(reader.GetOrdinal("AircraftModel")),
                });
            }

            return aircraft;
        }

        
        public List<Aircraft> GetAircraftByModel(string searchText)
        {
            var aircraftList = new List<Aircraft>();

            using var connection = DbConnectionFactory.CreateConnection();

            using var command = new SqlCommand(
                """
                SELECT AircraftID, AircraftNumber, AircraftModel,
                    TakeoffWeight, MaxSpeed
                FROM Aircraft
                WHERE AircraftModel LIKE @Search
                ORDER BY AircraftID;
                """, connection);

            command.Parameters.Add("@Search", SqlDbType.NVarChar, 150).Value = "%" + searchText.Trim() + "%";

            connection.Open();

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                aircraftList.Add(new Aircraft
                {
                    AircraftID = reader.GetInt32(reader.GetOrdinal("AircraftID")),
                    AircraftNumber = reader.GetString(reader.GetOrdinal("AircraftNumber")),
                    AircraftModel = reader.GetString(reader.GetOrdinal("AircraftModel")),
                    TakeoffWeight = reader.GetDecimal(reader.GetOrdinal("TakeoffWeight")),
                    MaxSpeed = reader.GetInt32(reader.GetOrdinal("MaxSpeed"))
                });
            }

            return aircraftList;
        }
        public List<Aircraft> GetAircraftByModelOrderByNumber(string searchText)
        {
            var aircraftList = new List<Aircraft>();

            using var connection = DbConnectionFactory.CreateConnection();

            using var command = new SqlCommand(
                """
                SELECT AircraftID, AircraftNumber, AircraftModel,
                    TakeoffWeight, MaxSpeed
                FROM Aircraft
                WHERE AircraftModel LIKE @Search
                ORDER BY AircraftNumber;
                """, connection);

            command.Parameters.Add("@Search", SqlDbType.NVarChar, 150).Value = "%" + searchText.Trim() + "%";

            connection.Open();

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                aircraftList.Add(new Aircraft
                {
                    AircraftID = reader.GetInt32(reader.GetOrdinal("AircraftID")),
                    AircraftNumber = reader.GetString(reader.GetOrdinal("AircraftNumber")),
                    AircraftModel = reader.GetString(reader.GetOrdinal("AircraftModel")),
                    TakeoffWeight = reader.GetDecimal(reader.GetOrdinal("TakeoffWeight")),
                    MaxSpeed = reader.GetInt32(reader.GetOrdinal("MaxSpeed"))
                });
            }

            return aircraftList;
        }
        public List<Aircraft> GetAircraftByModelOrderByModel(string searchText)
        {
            var aircraftList = new List<Aircraft>();

            using var connection = DbConnectionFactory.CreateConnection();

            using var command = new SqlCommand(
                """
                SELECT AircraftID, AircraftNumber, AircraftModel,
                    TakeoffWeight, MaxSpeed
                FROM Aircraft
                WHERE AircraftModel LIKE @Search
                ORDER BY AircraftModel;
                """, connection);

            command.Parameters.Add("@Search", SqlDbType.NVarChar, 150).Value = "%" + searchText.Trim() + "%";

            connection.Open();

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                aircraftList.Add(new Aircraft
                {
                    AircraftID = reader.GetInt32(reader.GetOrdinal("AircraftID")),
                    AircraftNumber = reader.GetString(reader.GetOrdinal("AircraftNumber")),
                    AircraftModel = reader.GetString(reader.GetOrdinal("AircraftModel")),
                    TakeoffWeight = reader.GetDecimal(reader.GetOrdinal("TakeoffWeight")),
                    MaxSpeed = reader.GetInt32(reader.GetOrdinal("MaxSpeed"))
                });
            }

            return aircraftList;
        }
        public List<Aircraft> GetAircraftByModelOrderByTakeOffWeight(string searchText)
        {
            var aircraftList = new List<Aircraft>();

            using var connection = DbConnectionFactory.CreateConnection();

            using var command = new SqlCommand(
                """
                SELECT AircraftID, AircraftNumber, AircraftModel,
                    TakeoffWeight, MaxSpeed
                FROM Aircraft
                WHERE AircraftModel LIKE @Search
                ORDER BY TakeoffWeight;
                """, connection);

            command.Parameters.Add("@Search", SqlDbType.NVarChar, 150).Value = "%" + searchText.Trim() + "%";

            connection.Open();

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                aircraftList.Add(new Aircraft
                {
                    AircraftID = reader.GetInt32(reader.GetOrdinal("AircraftID")),
                    AircraftNumber = reader.GetString(reader.GetOrdinal("AircraftNumber")),
                    AircraftModel = reader.GetString(reader.GetOrdinal("AircraftModel")),
                    TakeoffWeight = reader.GetDecimal(reader.GetOrdinal("TakeoffWeight")),
                    MaxSpeed = reader.GetInt32(reader.GetOrdinal("MaxSpeed"))
                });
            }

            return aircraftList;
        }
        public List<Aircraft> GetAircraftByModelOrderByMaxSpeed(string searchText)
        {
            var aircraftList = new List<Aircraft>();

            using var connection = DbConnectionFactory.CreateConnection();

            using var command = new SqlCommand(
                """
                SELECT AircraftID, AircraftNumber, AircraftModel,
                    TakeoffWeight, MaxSpeed
                FROM Aircraft
                WHERE AircraftModel LIKE @Search
                ORDER BY MaxSpeed;
                """, connection);

            command.Parameters.Add("@Search", SqlDbType.NVarChar, 150).Value = "%" + searchText.Trim() + "%";

            connection.Open();

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                aircraftList.Add(new Aircraft
                {
                    AircraftID = reader.GetInt32(reader.GetOrdinal("AircraftID")),
                    AircraftNumber = reader.GetString(reader.GetOrdinal("AircraftNumber")),
                    AircraftModel = reader.GetString(reader.GetOrdinal("AircraftModel")),
                    TakeoffWeight = reader.GetDecimal(reader.GetOrdinal("TakeoffWeight")),
                    MaxSpeed = reader.GetInt32(reader.GetOrdinal("MaxSpeed"))
                });
            }

            return aircraftList;
        }


        private static void AddParameters(SqlCommand command, Aircraft aircraft)
        {
            command.Parameters.Add("@AircraftID", SqlDbType.Int).Value = aircraft.AircraftID;
            command.Parameters.Add("@AircraftNumber", SqlDbType.NVarChar).Value = aircraft.AircraftNumber;
            command.Parameters.Add("@AircraftModel", SqlDbType.NVarChar).Value = aircraft.AircraftModel;
            command.Parameters.Add("@TakeoffWeight", SqlDbType.Decimal).Value = aircraft.TakeoffWeight;
            command.Parameters.Add("@MaxSpeed", SqlDbType.Int).Value = aircraft.MaxSpeed;
        }
    }
}
