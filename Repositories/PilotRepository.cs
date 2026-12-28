using Microsoft.Data.SqlClient;
using MilitaryAirfieldApp.Data;
using MilitaryAirfieldApp.Models;
using System.Data;

namespace MilitaryAirfieldApp.Repositories
{
    public class PilotRepository
    {
        public List<Pilot> GetAll()
        {
            var pilots = new List<Pilot>();

            using var connection = DbConnectionFactory.CreateConnection();
            using var command = new SqlCommand(
                """
                SELECT PilotID, FullName, RankName, Address, Phone, Education
                FROM Pilots
                ORDER BY FullName;
                """, connection);

            connection.Open();

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                pilots.Add(new Pilot
                {
                    PilotID = reader.GetInt32(reader.GetOrdinal("PilotID")),
                    FullName = reader.GetString(reader.GetOrdinal("FullName")),
                    RankName = reader.GetString(reader.GetOrdinal("RankName")),
                    Address = reader.GetString(reader.GetOrdinal("Address")),
                    Phone = reader.GetString(reader.GetOrdinal("Phone")),
                    Education = reader.GetString(reader.GetOrdinal("Education"))
                });
            }

            return pilots;
        }
        public void Add(Pilot pilot)
        {
            using var connection = DbConnectionFactory.CreateConnection();

            using var command = new SqlCommand(
                """
                INSERT INTO Pilots (FullName, RankName, Address, Phone, Education)
                VALUES (@FullName, @RankName, @Address, @Phone, @Education);
                """, connection);

            AddParameters(command, pilot);

            connection.Open();
            command.ExecuteNonQuery();
        }
        public void Update(Pilot pilot)
        {
            using var connection = DbConnectionFactory.CreateConnection();

            using var command = new SqlCommand(
                """
                UPDATE Pilots
                SET FullName = @FullName,
                    RankName = @RankName,
                    Address = @Address,
                    Phone = @Phone,
                    Education = @Education
                WHERE PilotID = @PilotID;
                """, connection);

            AddParameters(command, pilot);          

            connection.Open();
            command.ExecuteNonQuery();
        }
        public void Delete(int id)
        {
            using var connection = DbConnectionFactory.CreateConnection();

            using var command = new SqlCommand("DELETE FROM Pilots WHERE PilotID = @PilotID;", connection);
            command.Parameters.Add("@PilotID", SqlDbType.Int).Value = id;

            connection.Open();
            command.ExecuteNonQuery();
        }
       
        public List<Pilot> GetPilotsByFullName(string searchTextFullName)
        {
            var pilots = new List<Pilot>();

            using var connection = DbConnectionFactory.CreateConnection();

            using var command = new SqlCommand(
                """
                SELECT PilotID, FullName, RankName,
                       Address, Phone, Education
                FROM Pilots
                WHERE FullName LIKE @SearchFullName
                """, connection);

            command.Parameters.Add("@SearchFullName", SqlDbType.NVarChar, 150).Value = "%" + searchTextFullName.Trim() + "%";          

            connection.Open();

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                pilots.Add(new Pilot
                {
                    PilotID = reader.GetInt32(reader.GetOrdinal("PilotID")),
                    FullName = reader.GetString(reader.GetOrdinal("FullName")),
                    RankName = reader.GetString(reader.GetOrdinal("RankName")),
                    Address = reader.GetString(reader.GetOrdinal("Address")),
                    Phone = reader.GetString(reader.GetOrdinal("Phone")),
                    Education = reader.GetString(reader.GetOrdinal("Education"))
                });
            }

            return pilots;
        }
        public List<Pilot> GetPilotsByRankAndFullName(string searchTextFullName, string searchTextRank)
        {
            var pilots = new List<Pilot>();

            using var connection = DbConnectionFactory.CreateConnection();

            using var command = new SqlCommand(
                """
                SELECT PilotID, FullName, RankName,
                       Address, Phone, Education
                FROM Pilots
                WHERE FullName LIKE @SearchFullName
                   AND RankName LIKE @SearchRank
                """, connection);

            command.Parameters.Add("@SearchFullName", SqlDbType.NVarChar, 150).Value = "%" + searchTextFullName.Trim() + "%";
            command.Parameters.Add("@SearchRank", SqlDbType.NVarChar, 150).Value = "%" + searchTextRank.Trim() + "%";

            connection.Open();

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                pilots.Add(new Pilot
                {
                    PilotID = reader.GetInt32(reader.GetOrdinal("PilotID")),
                    FullName = reader.GetString(reader.GetOrdinal("FullName")),
                    RankName = reader.GetString(reader.GetOrdinal("RankName")),
                    Address = reader.GetString(reader.GetOrdinal("Address")),
                    Phone = reader.GetString(reader.GetOrdinal("Phone")),
                    Education = reader.GetString(reader.GetOrdinal("Education"))
                });
            }

            return pilots;
        }


        public List<Pilot> GetPilotsByRank(string rankName)
        {
            var pilots = new List<Pilot>();

            using var connection = DbConnectionFactory.CreateConnection();
            using var command = new SqlCommand("GetPilotsByRank", connection);

            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@Rank", SqlDbType.NVarChar, 80).Value = "%" + rankName.Trim() + "%";

            connection.Open();

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                pilots.Add(new Pilot
                {
                    PilotID = reader.GetInt32(reader.GetOrdinal("PilotID")),
                    FullName = reader.GetString(reader.GetOrdinal("FullName")),
                    RankName = reader.GetString(reader.GetOrdinal("RankName")),
                    Address = reader.GetString(reader.GetOrdinal("Address")),
                    Phone = reader.GetString(reader.GetOrdinal("Phone")),
                    Education = reader.GetString(reader.GetOrdinal("Education"))
                });
            }

            return pilots;
        }
        public List<Pilot> GetPilotsByFlightDate(DateTime date)
        {
            var pilots = new List<Pilot>();

            using var connection = DbConnectionFactory.CreateConnection();
            using var command = new SqlCommand("GetPilotsByFlightDate", connection);

            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@FlightDate", SqlDbType.Date).Value = date.Date;

            connection.Open();

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                pilots.Add(new Pilot
                {
                    FullName = reader.GetString(reader.GetOrdinal("FullName")),
                    RankName = reader.GetString(reader.GetOrdinal("RankName")),
                    Address = reader.GetString(reader.GetOrdinal("Address")),
                    Phone = reader.GetString(reader.GetOrdinal("Phone")),
                });
            }

            return pilots;
        }
        public DataTable GetMonthlyPilotFlights()
        {
            var table = new DataTable();

            using var connection = DbConnectionFactory.CreateConnection();
            using var command = new SqlCommand("GetMonthlyPilotFlights", connection);

            command.CommandType = CommandType.StoredProcedure;

            using var adapter = new SqlDataAdapter(command);
            adapter.Fill(table);

            return table;
        }        
        

        private static void AddParameters(SqlCommand command, Pilot pilot) 
        {
            command.Parameters.Add("@PilotID", SqlDbType.Int).Value = pilot.PilotID;
            command.Parameters.Add("@FullName", SqlDbType.NVarChar, 150).Value = pilot.FullName;
            command.Parameters.Add("@RankName", SqlDbType.NVarChar, 80).Value = pilot.RankName;
            command.Parameters.Add("@Address", SqlDbType.NVarChar, 250).Value = pilot.Address;
            command.Parameters.Add("@Phone", SqlDbType.NVarChar, 30).Value = pilot.Phone;
            command.Parameters.Add("@Education", SqlDbType.NVarChar, 150).Value = pilot.Education;
        }
    }
}
