using System.Data;
using Microsoft.Data.SqlClient;

namespace Warehouse.Test.Repositories.DbTools;

internal static class DbHelper
{
    private const string ConnectionString = "server=.; database=G16_Warehouse_Test; Integrated Security=true; TrustServerCertificate=true";

    public static void SeedTestData() => ExecuteStoredProcedure("udp_SeedTestData");

    public static void ClearTestData() => ExecuteStoredProcedure("udp_ClearTestData");

    private static void ExecuteStoredProcedure(string procedureName)
    {
        using var connection = new SqlConnection(ConnectionString);
        using var command = connection.CreateCommand();
        command.CommandText = procedureName;
        command.CommandType = CommandType.StoredProcedure;
        connection.Open();
        command.ExecuteNonQuery();
    }
}