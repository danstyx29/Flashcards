public static class DatabaseConfig
{
    private const string ConnectionStringEnvVar = "FLASHCARDS_DB_CONNECTION";

    public static string GetConnectionString()
    {
        string? connectionString = Environment.GetEnvironmentVariable(ConnectionStringEnvVar);

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                $"Set the {ConnectionStringEnvVar} environment variable to a valid database connection string.");
        }

        return connectionString;
    }
}
