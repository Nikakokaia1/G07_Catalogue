using DatabaseHelper.Shared.Abstract;
using Microsoft.Data.SqlClient;

namespace DatabaseHelper.SqlServer;

public sealed class Database : Database<SqlConnection, SqlCommand, SqlDataReader>
{
    public Database(string connectionString) : base(connectionString) { }
}