using Microsoft.Data.SqlClient;
using System.Data;

namespace AdoNetFundamentals.Exercises;

public class SqlCommandInsertExercise
{
    public static void Run()
    {
        string connectionString =
            "Server=localhost;" +
            "Database=AdoNetLab;" +
            "Integrated Security=True;" +
            "TrustServerCertificate=True;";

        string query =
            "INSERT INTO dbo.Students (Name, Age) " +
            "VALUES (@Name, @Age);";

        using SqlConnection connection =
            new SqlConnection(connectionString);

        using SqlCommand command =
            new SqlCommand(query, connection);

        command.Parameters.Add("@Name", SqlDbType.NVarChar, 100)
                          .Value = "Youssef";

        command.Parameters.Add("@Age", SqlDbType.Int)
                          .Value = 22;

        try
        {
            Console.WriteLine("Ouverture de la connexion...");

            connection.Open();

            Console.WriteLine("Connexion réussie.");

            int rowsAffected = command.ExecuteNonQuery();

            Console.WriteLine(
                $"{rowsAffected} étudiant(s) inséré(s) avec succès."
            );
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"Erreur SQL : {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur générale : {ex.Message}");
        }
    }
}