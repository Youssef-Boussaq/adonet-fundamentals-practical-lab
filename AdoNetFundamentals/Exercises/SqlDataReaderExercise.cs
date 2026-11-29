using Microsoft.Data.SqlClient;

namespace AdoNetFundamentals.Exercises;

public class SqlDataReaderExercise
{
    public static void Run()
    {
        string connectionString =
            "Server=localhost;" +
            "Database=AdoNetLab;" +
            "Integrated Security=True;" +
            "TrustServerCertificate=True;";

        string query =
            "SELECT Id, Name, Age, CreatedAt " +
            "FROM dbo.Students;";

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

            using SqlDataReader reader =
                command.ExecuteReader();

            Console.WriteLine("=== LISTE DES ÉTUDIANTS ===");
            Console.WriteLine();

            while (reader.Read())
            {
                int id = reader.GetInt32(0);
                string name = reader.GetString(1);
                int age = reader.GetInt32(2);
                DateTime createdAt = reader.GetDateTime(3);

                Console.WriteLine($"Id         : {id}");
                Console.WriteLine($"Nom        : {name}");
                Console.WriteLine($"Age        : {age}");
                Console.WriteLine($"Created At : {createdAt}");
                Console.WriteLine("----------------------------");
            }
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