using Microsoft.Data.SqlClient;

class Program
{
    static void Main(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("BookingDb")
            ?? "Server=localhost;Database=BookingsDB;Trusted_Connection=True;TrustServerCertificate=True;";

        var scriptsPath = Path.Combine(Directory.GetCurrentDirectory(), "../Bookly.Sql/Tables");

        var files = Directory.GetFiles(scriptsPath, "*.sql");
        Array.Sort(files);

        using var connection = new SqlConnection(connectionString);
        connection.Open();

        foreach (var file in files)
        {
            Console.WriteLine($"Running {Path.GetFileName(file)}...");

            var sql = File.ReadAllText(file);

            using var command = new SqlCommand(sql, connection);
            command.ExecuteNonQuery();
        }

        Console.WriteLine("All scripts executed successfully!");
    }
}