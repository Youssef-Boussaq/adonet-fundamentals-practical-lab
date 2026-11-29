
using Microsoft.Data.SqlClient;
using System.Data;

namespace AdoNetFundamentals.Exercises;

public class DataTableLoadExercise
{
    public static void Run()
    {
        string connectionString =
            "Server=localhost;" +
            "Database=AdoNetLab;" +
            "Integrated Security=True;" +
            "TrustServerCertificate=True;";

        string query =
            "SELECT Id, Name, Age, CreatedAt FROM dbo.Students;";

        using SqlConnection connection =
            new SqlConnection(connectionString);

        using SqlCommand command =
            new SqlCommand(query, connection);

        try
        {
            Console.WriteLine("=== DATATABLE LOAD EXERCISE ===");

            connection.Open();

            using SqlDataReader reader =
                command.ExecuteReader();

            DataTable dataTable = new DataTable();

            dataTable.Load(reader);

            foreach (DataRow row in dataTable.Rows)
            {
                Console.WriteLine($"Id         : {row["Id"]}");
                Console.WriteLine($"Name       : {row["Name"]}");
                Console.WriteLine($"Age        : {row["Age"]}");
                Console.WriteLine($"Created At : {row["CreatedAt"]}");
                Console.WriteLine("----------------------------");
            }

            Console.WriteLine(
                $"Total étudiants : {dataTable.Rows.Count}");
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
