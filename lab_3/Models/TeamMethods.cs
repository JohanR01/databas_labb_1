using Npgsql;

namespace lab_3.Models;

public class TeamMethods
{
    private readonly string _connectionString =
    "Host=localhost;Port=5433;Username=admin;Password=admin123;Database=racing";

public TeamMethods() { }

    public List<TeamDetails> GetTeams(out string errormsg)
    {
        var teams = new List<TeamDetails>();
        errormsg = "";

        using var conn = new NpgsqlConnection(_connectionString);
        try
        {
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT teams_id, name, country FROM teams", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                teams.Add(new TeamDetails
                {
                    TeamsID = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Country = reader.GetString(2)
                });
            }
        }
        catch (Exception e)
        {
            errormsg = e.Message;
        }
        return teams;
    }
}
