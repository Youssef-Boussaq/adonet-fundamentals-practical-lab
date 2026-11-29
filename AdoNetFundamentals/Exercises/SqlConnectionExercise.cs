using Microsoft.Data.SqlClient;

namespace AdoNetFundamentals.Exercises;

public static class SqlConnectionExercise
{
    public static async Task RunAsync()
    {
        var connectionString =
            "Server=localhost;Database=master;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";

        await using var connection = new SqlConnection(connectionString);

        Console.WriteLine("Ouverture de la connexion...");
        await connection.OpenAsync();

        Console.WriteLine($"Connexion réussie à : {connection.DataSource}");
        Console.WriteLine($"Version SQL Server : {connection.ServerVersion}");
    }
}