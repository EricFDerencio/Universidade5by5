using Microsoft.Data.SqlClient;

public static class ConnectionDB
{
    public static string _connectionString { get; set; } =
        "Data Source=localhost,1433;" +
        "Initial Catalog=Faculdade;" +
        "User ID=sa;" +
        "Password=SuaSenha@Forte123;" +
        "TrustServerCertificate=True;";

    public static SqlConnection CreateConnection()
    {
        return new SqlConnection(_connectionString);
    }
}