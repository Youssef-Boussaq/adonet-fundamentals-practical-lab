using Microsoft.Data.SqlClient;
using System.Data;

namespace AdoNetFundamentals.Exercises;

public class DataSetExercise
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

        SqlDataAdapter adapter =
            new SqlDataAdapter(query, connection);

        DataSet dataSet = new DataSet();

        try
        {
            Console.WriteLine("=== DATASET EXERCISE ===");
            Console.WriteLine();

            adapter.Fill(dataSet, "Students");

            DataTable studentsTable =
                dataSet.Tables["Students"]!;

            foreach (DataRow row in studentsTable.Rows)
            {
                Console.WriteLine($"Id         : {row["Id"]}");
                Console.WriteLine($"Name       : {row["Name"]}");
                Console.WriteLine($"Age        : {row["Age"]}");
                Console.WriteLine($"Created At : {row["CreatedAt"]}");
                Console.WriteLine("----------------------------");
            }

            Console.WriteLine();
            Console.WriteLine(
                $"Total étudiants : {studentsTable.Rows.Count}");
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