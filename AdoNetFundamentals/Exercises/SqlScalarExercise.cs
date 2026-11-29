using Microsoft.Data.SqlClient;

namespace AdoNetFundamentals.Exercises;

public class SqlScalarExercise
{
    public static void Run()
    {
        string connectionString =
            "Server=localhost;" +
            "Database=AdoNetLab;" +
            "Integrated Security=True;" +
            "TrustServerCertificate=True;";

        string query = "SELECT COUNT(*) FROM dbo.Students;";

        using SqlConnection connection =
            new SqlConnection(connectionString);

        using SqlCommand command =
            new SqlCommand(query, connection);

        try
        {
            Console.WriteLine("Connexion à SQL Server...");
            connection.Open();

            Console.WriteLine("Connexion réussie.");
            Console.WriteLine();

            object? result = command.ExecuteScalar();

            int totalStudents = Convert.ToInt32(result);

            Console.WriteLine("=== STATISTIQUES ===");
            Console.WriteLine($"Nombre total d'étudiants : {totalStudents}");
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"Erreur SQL : {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur : {ex.Message}");
        }
    }
}