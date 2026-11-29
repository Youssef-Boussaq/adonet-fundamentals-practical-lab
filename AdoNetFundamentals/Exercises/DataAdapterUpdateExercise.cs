using Microsoft.Data.SqlClient;
using System.Data;

namespace AdoNetFundamentals.Exercises;

public class DataAdapterUpdateExercise
{
    public static void Run()
    {
        string connectionString =
            "Server=localhost;" +
            "Database=AdoNetLab;" +
            "Integrated Security=True;" +
            "TrustServerCertificate=True;";

        string selectQuery =
            "SELECT Id, Name, Age FROM dbo.Students;";

        using SqlConnection connection =
            new SqlConnection(connectionString);

        SqlDataAdapter adapter =
            new SqlDataAdapter(selectQuery, connection);

        SqlCommandBuilder commandBuilder =
            new SqlCommandBuilder(adapter);

        DataSet dataSet = new DataSet();

        try
        {
            // 1. Charger les étudiants
            adapter.Fill(dataSet, "Students");

            DataTable table =
                dataSet.Tables["Students"]!;

            // 2. Vérifier qu'il existe au moins un étudiant
            if (table.Rows.Count == 0)
            {
                Console.WriteLine("Aucun étudiant trouvé.");
                return;
            }

            // 3. Afficher le premier étudiant avant modification
            Console.WriteLine("=== AVANT MODIFICATION ===");

            Console.WriteLine(
                $"Nom : {table.Rows[0]["Name"]}");

            // 4. Modifier le nom en mémoire
            table.Rows[0]["Name"] = "Updated Name";

            // 5. Envoyer les modifications vers SQL Server
            int rowsUpdated = adapter.Update(table);

            Console.WriteLine();
            Console.WriteLine("=== RÉSULTAT ===");
            Console.WriteLine($"Lignes mises à jour : {rowsUpdated}");
            Console.WriteLine("Modification effectuée !");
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