using DatabaseHelper.Shared.Abstract;
using Oracle.ManagedDataAccess.Client;

namespace DatabaseHelper.OracleServer;

public sealed class Database : Database<OracleConnection, OracleCommand, OracleDataReader>
{
    public Database(string connectionString) : base(connectionString) { }
}
