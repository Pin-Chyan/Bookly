using Microsoft.Data.SqlClient;

var connectionString = Environment.GetEnvironmentVariable("BookingDb")
    ?? "Server=localhost;Database=BookingsDB;Trusted_Connection=True;TrustServerCertificate=True;";

var tablesPath = Path.Combine(AppContext.BaseDirectory, "Tables");
var orderFile = Path.Combine(tablesPath, "../tableOrder.txt");

var orderedFiles = File.ReadAllLines(orderFile)
    .Select(line => line.Trim())
    .Where(line => !string.IsNullOrEmpty(line))
    .ToList();

using var connection = new SqlConnection(connectionString);
connection.Open();

Console.WriteLine("------------------------------------------");
Console.WriteLine("Drop Tables");
foreach (var name in Enumerable.Reverse(orderedFiles))
{
    var tableName = Path.GetFileNameWithoutExtension(name);
    using var cmd = new SqlCommand($"DROP TABLE IF EXISTS [{tableName}];", connection);
    cmd.ExecuteNonQuery();
    Console.WriteLine($"Dropped Table: {tableName}");
}

Console.WriteLine("------------------------------------------");
Console.WriteLine("Creating Tables");
foreach (var name in orderedFiles)
{
    var file = Path.Combine(tablesPath, name);
    var sql = File.ReadAllText(file).Trim();
    if (string.IsNullOrEmpty(sql))
        continue;

    Console.WriteLine($"Created Table: {name}");
    using var cmd = new SqlCommand(sql, connection);
    cmd.ExecuteNonQuery();
}

Console.WriteLine("------------------------------------------");
Console.WriteLine("All scripts executed successfully!");