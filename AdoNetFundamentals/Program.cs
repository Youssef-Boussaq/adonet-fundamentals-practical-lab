
using AdoNetFundamentals.Exercises;

Console.Title = "ADO.NET Fundamentals - SQL Server";

bool running = true;

while (running)
{
    Console.Clear();

    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("==============================================");
    Console.WriteLine("           ADO.NET FUNDAMENTALS");
    Console.WriteLine("==============================================");
    Console.ResetColor();

    Console.WriteLine();
    Console.WriteLine("  DATABASE : AdoNetLab");
    Console.WriteLine("  SERVER   : localhost");
    Console.WriteLine();

    Console.WriteLine("--------------- EXERCISES ----------------");
    Console.WriteLine();

    Console.WriteLine("  1. SqlConnection       - Test Connection");
    Console.WriteLine("  2. SqlCommand          - Insert Student");
    Console.WriteLine("  3. SqlDataReader       - Display Students");
    Console.WriteLine("  4. ExecuteScalar       - Statistics");
    Console.WriteLine("  5. DataSet             - Load Students");
    Console.WriteLine("  6. DataAdapter         - Update Student");
    Console.WriteLine("  7. DataTable.Load      - Load from Reader");

    Console.WriteLine();
    Console.WriteLine("  0. Exit");
    Console.WriteLine();

    Console.Write("Choose an option: ");

    string? choice = Console.ReadLine();

    Console.Clear();

    try
    {
        switch (choice)
        {
            case "1":
                Console.WriteLine("=== SQL CONNECTION ===");
                await SqlConnectionExercise.RunAsync();
                break;

            case "2":
                Console.WriteLine("=== INSERT STUDENT ===");
                SqlCommandInsertExercise.Run();
                break;

            case "3":
                Console.WriteLine("=== DISPLAY STUDENTS ===");
                SqlDataReaderExercise.Run();
                break;

            case "4":
                Console.WriteLine("=== STUDENT STATISTICS ===");
                SqlScalarExercise.Run();
                break;

            case "5":
                Console.WriteLine("=== DATASET ===");
                DataSetExercise.Run();
                break;

            case "6":
                Console.WriteLine("=== UPDATE STUDENT ===");
                DataAdapterUpdateExercise.Run();
                break;

            case "7":
                Console.WriteLine("=== DATATABLE LOAD ===");
                DataTableLoadExercise.Run();
                break;

            case "0":
                running = false;
                Console.WriteLine("Goodbye!");
                break;

            default:
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid option. Try again.");
                Console.ResetColor();
                break;
        }
    }
    catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"Application error: {ex.Message}");
        Console.ResetColor();
    }

    if (running)
    {
        Console.WriteLine();
        Console.WriteLine("----------------------------------------------");
        Console.WriteLine("Press ENTER to return to the main menu...");
        Console.ReadLine();
    }
}
