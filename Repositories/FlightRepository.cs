using Microsoft.Data.SqlClient;
using MilitaryAirfieldApp.Data;
using MilitaryAirfieldApp.Models;
using System.Data;

namespace MilitaryAirfieldApp.Repositories
{
    public class FlightRepository
    {
        public List<Flight> GetAll()
        {
            var flights = new List<Flight>();

            using var connection = DbConnectionFactory.CreateConnection();
            using var command = new SqlCommand(
                """
                SELECT FlightID, FlightNumber, AircraftID, FlightDate, PilotID, FlightTime
                FROM Flights
                ORDER BY FlightTime DESC, FlightID DESC;
                """, connection);

            connection.Open();

            using var reader = command.ExecuteReader();
            while (reader.Read()) 
            { 
                flights.Add(new Flight 
                { 
                    FlightID = reader.GetInt32(reader.GetOrdinal("FlightID")),
                    FlightNumber = reader.GetString(reader.GetOrdinal("FlightNumber")),
                    AircraftID = reader.GetInt32(reader.GetOrdinal("AircraftID")),
                    FlightDate = reader.GetDateTime(reader.GetOrdinal("FlightDate")),
                    PilotID = reader.GetInt32(reader.GetOrdinal("PilotID")),
                    FlightTime = reader.GetDecimal(reader.GetOrdinal("FlightTime"))
                });
            }

            return flights;
        }
        public List<FlightView> GetAllForDisplay()
        {
            var flights = new List<FlightView>();

            using var connection = DbConnectionFactory.CreateConnection();

            using var command = new SqlCommand(
                """
                SELECT
                    F.FlightID,
                    F.FlightNumber,
                    P.FullName AS PilotName,
                    A.AircraftNumber,
                    F.FlightDate,
                    F.FlightTime
                FROM Flights F
                    INNER JOIN Pilots P ON F.PilotID = P.PilotID
                    INNER JOIN Aircraft A ON F.AircraftID = A.AircraftID
                ORDER BY F.FlightDate DESC, F.FlightID DESC;
                """, connection);

            connection.Open();

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                flights.Add(new FlightView
                {
                    FlightID = reader.GetInt32(reader.GetOrdinal("FlightID")),
                    FlightNumber = reader.GetString(reader.GetOrdinal("FlightNumber")),
                    PilotName = reader.GetString(reader.GetOrdinal("PilotName")),
                    AircraftNumber = reader.GetString(reader.GetOrdinal("AircraftNumber")),
                    FlightDate = reader.GetDateTime(reader.GetOrdinal("FlightDate")),
                    FlightTime = reader.GetDecimal(reader.GetOrdinal("FlightTime"))
                });
            }

            return flights;
        }

        public void Add(Flight flight)
        {
            if (flight == null)
                throw new ArgumentNullException(nameof(flight));

            using var connection = DbConnectionFactory.CreateConnection();

            using var command = new SqlCommand(
                """
                INSERT INTO Flights
                    (FlightNumber, AircraftID, FlightDate, PilotID, FlightTime)
                VALUES
                    (@FlightNumber, @AircraftID, @FlightDate, @PilotID, @FlightTime);
                
                SELECT CAST(SCOPE_IDENTITY() AS INT);
                """, connection);

            AddParameters(command, flight);

            connection.Open();
            command.ExecuteNonQuery();
        }
        public void Update(Flight flight)
        {
            if (flight == null)
                throw new ArgumentNullException(nameof(flight));

            using var connection = DbConnectionFactory.CreateConnection();

            using var command = new SqlCommand(
                """
                UPDATE Flights
                SET FlightNumber = @FlightNumber,
                    AircraftID = @AircraftID,
                    FlightDate = @FlightDate,
                    PilotID = @PilotID,
                    FlightTime = @FlightTime
                WHERE FlightID = @FlightID;
                """, connection);

            AddParameters(command, flight);

            connection.Open();
            command.ExecuteNonQuery();
        }
        public void Delete(int id)
        {
            using var connection = DbConnectionFactory.CreateConnection();

            using var command = new SqlCommand("DELETE FROM Flights WHERE FlightID = @FlightID;", connection);
            command.Parameters.Add("@FlightID", SqlDbType.Int).Value = id;

            connection.Open();
            command.ExecuteNonQuery();
        }

        public Flight GetById(int id)
        {
            using var connectionn = DbConnectionFactory.CreateConnection();
            using var command = new SqlCommand(
                """
                SELECT FlightID, FlightNumber, AircraftId, FlightDate,
                        PilotID, FlightTime
                FROM Flights
                WHERE FlightID = @FlightID;
                """, connectionn);

            connectionn.Open();

            command.Parameters.AddWithValue("@FlightID", id);

            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return MapFlight(reader);
            }            

            return null;
        }
        public List<FlightView> GetFlightsByDate(DateTime? date)
        {
            var flights = new List<FlightView>();

            using var connection = DbConnectionFactory.CreateConnection();

            using var command = new SqlCommand(
                """
                SELECT F.FlightID,
                    F.FlightNumber,
                    P.FullName AS PilotName,
                    A.AircraftNumber,
                    F.FlightDate,
                    F.FlightTime
                FROM Flights F
                    INNER JOIN Pilots P ON F.PilotID = P.PilotID
                    INNER JOIN Aircraft A ON F.AircraftID = A.AircraftID
                WHERE(@date IS NULL OR F.FlightDate = @date)                    
                """, connection);

            command.Parameters.Add("@date", SqlDbType.DateTime).Value = date.HasValue ? date.Value.Date : DBNull.Value;

            connection.Open();

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                flights.Add(new FlightView
                {
                    FlightID = reader.GetInt32(reader.GetOrdinal("FlightID")),
                    FlightNumber = reader.GetString(reader.GetOrdinal("FlightNumber")),
                    PilotName = reader.GetString(reader.GetOrdinal("PilotName")),
                    AircraftNumber = reader.GetString(reader.GetOrdinal("AircraftNumber")),
                    FlightDate = reader.GetDateTime(reader.GetOrdinal("FlightDate")),
                    FlightTime = reader.GetDecimal(reader.GetOrdinal("FlightTime"))
                });
            }

            return flights;
        }


        public List<FlightView> GetFlightsByDateForReport(DateTime date)
        {
            var flights = new List<FlightView>();

            using var connection = DbConnectionFactory.CreateConnection();
            using var command = new SqlCommand("GetFlightsByDate", connection);

            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@FlightDate", SqlDbType.Date).Value = date.Date;

            connection.Open();

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                flights.Add(new FlightView
                {
                    FlightID = reader.GetInt32(reader.GetOrdinal("FlightID")),
                    FlightNumber = reader.GetString(reader.GetOrdinal("FlightNumber")),
                    PilotName = reader.GetString(reader.GetOrdinal("PilotName")),
                    AircraftNumber = reader.GetString(reader.GetOrdinal("AircraftNumber")),
                    FlightDate = reader.GetDateTime(reader.GetOrdinal("FlightDate")),
                    FlightTime = reader.GetDecimal(reader.GetOrdinal("FlightTime"))
                });
            }

            return flights;
        }
        public DataTable GetPilotFlightCounts()
        {
            var table = new DataTable();

            using var connection = DbConnectionFactory.CreateConnection();            
            using var command = new SqlCommand("GetPilotFlightTotals", connection);


            using var adapter = new SqlDataAdapter(command);
            adapter.Fill(table);

            return table;
        }


        private static void AddParameters(SqlCommand command, Flight flight)
        {
            command.Parameters.Add("@FlightID", SqlDbType.Int).Value = flight.FlightID;
            command.Parameters.Add("@FlightNumber", SqlDbType.NVarChar, 30).Value = flight.FlightNumber;
            command.Parameters.Add("@AircraftId", SqlDbType.Int).Value = flight.AircraftID;
            command.Parameters.Add("@FlightDate", SqlDbType.Date).Value = flight.FlightDate;
            command.Parameters.Add("@PilotId", SqlDbType.Int).Value = flight.PilotID;
            command.Parameters.Add("@FlightTime", SqlDbType.Decimal).Value = flight.FlightTime;
        }
        private static Flight MapFlight(SqlDataReader reader)
        {
            return new Flight
            {
                FlightID = reader.GetInt32(0),
                FlightNumber = reader.GetString(1),
                AircraftID = reader.GetInt32(2),
                FlightDate = reader.GetDateTime(3),
                PilotID = reader.GetInt32(4),
                FlightTime = reader.GetDecimal(5)
            };
        }
    }
}
