using DatabaseHelper.Shared.Abstract;
using MySql.Data.MySqlClient;

namespace DatabaseHelper.MySqlServer;

public sealed class Database : Database<MySqlConnection, MySqlCommand, MySqlDataReader>
{
    public Database(string connectionString) : base(connectionString) { }
}
