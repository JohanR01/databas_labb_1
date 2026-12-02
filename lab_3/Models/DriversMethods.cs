using Npgsql;

namespace lab_3.Models;

public class DriversMethods
{
    private readonly string _connectionString =
    "Host=localhost;Port=5433;Username=admin;Password=admin123;Database=racing";

public DriversMethods() { }

    public List<DriversDetails> GetDrivers(out string errormsg)
    {
        var drivers = new List<DriversDetails>();
        errormsg = "";

        using var conn = new NpgsqlConnection(_connectionString);
        try
        {
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT drivers_id, name, birth_date_year, team_id FROM drivers", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                drivers.Add(new DriversDetails
                {
                    DriversID = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    BirthDateYear = reader.GetInt32(2),
                    TeamID = reader.GetInt32(3)
                });
            }
        }
        catch (Exception e)
        {
            errormsg = e.Message;
        }
        return drivers;
    }
}
