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

    public int InsertTeam(TeamDetails team, out string errormsg)
    {
        errormsg = "";

        using var conn = new NpgsqlConnection(_connectionString);
        try
        {
            conn.Open();
            using var cmd = new NpgsqlCommand(
            "INSERT INTO teams (name, country) VALUES (@name, @country)", conn);
            cmd.Parameters.AddWithValue("name", team.Name);
            cmd.Parameters.AddWithValue("country", team.Country);
            return cmd.ExecuteNonQuery();
        }
        catch (Exception e)
        {
            errormsg = e.Message;
            return 0;
        }
    }
    public TeamDetails? GetTeamById(int id, out string errormsg)
    {
        errormsg = "";
        using var conn = new NpgsqlConnection(_connectionString);
        try
        {
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT teams_id, name, country FROM teams WHERE teams_id = @id", conn);
            cmd.Parameters.AddWithValue("id",id);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new TeamDetails
                {
                    TeamsID = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Country = reader.GetString(2)
                };
            }
            errormsg = "Laget hittades inte.";
        }
        catch (Exception e)
        {
            errormsg = e.Message;
        }
        return null;
    }
    public int UpdateTeam (TeamDetails team, out string errormsg)
    {
        errormsg = "";
        using var conn = new NpgsqlConnection(_connectionString);
        try
        {
            conn.Open();
            using var cmd = new NpgsqlCommand("UPDATE teams SET name = @name, country = @country WHERE teams_id = @id", conn);
            cmd.Parameters.AddWithValue("name", team.Name);
            cmd.Parameters.AddWithValue("country", team.Country);
            cmd.Parameters.AddWithValue("id", team.TeamsID);
            return cmd.ExecuteNonQuery();   // antal ändrade rader
        }
        catch (Exception e)
        {
        errormsg = e.Message;
        return 0;
        }

        
    }
}
