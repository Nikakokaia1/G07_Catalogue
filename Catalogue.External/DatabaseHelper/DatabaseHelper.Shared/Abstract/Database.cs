using DatabaseHelper.Shared.Interfaces;
using System.Data;

namespace DatabaseHelper.Shared.Abstract;

public abstract class Database<TConnection, TCommand, TDataReader> : IDatabase<TConnection, TCommand, TDataReader>
    where TConnection : IDbConnection, new()
    where TCommand : IDbCommand
    where TDataReader : IDataReader
{
    private readonly string _connectionString;
    private TConnection? _connection;
    private IDbTransaction? _transaction;
    private bool _disposed;

    protected Database(string connectionString) => _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));

    public string ConnectionString => _connectionString;

    public TConnection GetConnection() => _connection ??= CreateConnection(_connectionString);
   
    public TCommand GetCommand(string commandText, CommandType commandType, params IDbDataParameter[] parameters)
    {
        var command = CreateCommand();
        command.Connection = GetConnection();
        command.CommandText = commandText;
        command.CommandType = commandType;
        command.Transaction = _transaction;

        foreach (var p in parameters)
            command.Parameters.Add(p);

        return command;
    }

    public TCommand GetCommand(string commandText, params IDbDataParameter[] parameters) => GetCommand(commandText, CommandType.Text, parameters);

    public int ExecuteNonQuery(string commandText, CommandType commandType, params IDbDataParameter[] parameters)
    {
        using var command = CreateOpenCommand(commandText, commandType, parameters);
        return command.ExecuteNonQuery();
    }

    public int ExecuteNonQuery(string commandText, params IDbDataParameter[] parameters) => ExecuteNonQuery(commandText, CommandType.Text, parameters);

    public object? ExecuteScalar(string commandText, CommandType commandType, params IDbDataParameter[] parameters)
    {
        using var command = CreateOpenCommand(commandText, commandType, parameters);
        return command.ExecuteScalar();
    }
    
    public object? ExecuteScalar(string commandText, params IDbDataParameter[] parameters) => ExecuteScalar(commandText, CommandType.Text, parameters);

    public TDataReader ExecuteReader(string commandText, CommandType commandType, params IDbDataParameter[] parameters)
    {
        var command = CreateOpenCommand(commandText, commandType, parameters);
        return (TDataReader)command.ExecuteReader();
    }

    public TDataReader ExecuteReader(string commandText, params IDbDataParameter[] parameters) => ExecuteReader(commandText, CommandType.Text, parameters);

    public void OpenConnection()
    {
        var connection = GetConnection();
        if (connection.State != ConnectionState.Open)
            connection.Open();
    }

    public void CloseConnection()
    {
        if (_connection == null)
            return;
        if (_connection.State != ConnectionState.Closed)
            _connection.Close();
    }

    public void BeginTransaction()
    {
        if (_transaction != null)
        {
            throw new InvalidOperationException("A transaction is already in progress.");
        }
        OpenConnection();
        _transaction = GetConnection().BeginTransaction();
    }

    public void CommitTransaction()
    {
        if (_transaction == null)
        {
            throw new InvalidOperationException("No transaction in progress.");
        }
        _transaction.Commit();
        _transaction.Dispose();
        _transaction = null;
    }

    public void RollbackTransaction()
    {
        if (_transaction == null)
        {
            throw new InvalidOperationException("No transaction in progress.");
        }
        _transaction.Rollback();
        _transaction.Dispose();
        _transaction = null;
    }

    public IDbDataParameter CreateParameter(string name, DbType type, object? value)
    {
        var command = CreateCommand(); 
        var parameter = command.CreateParameter();

        parameter.ParameterName = name;
        parameter.DbType = type;
        parameter.Value = value ?? DBNull.Value;

        return parameter;
    }


    private TConnection CreateConnection(string connectionString) => new TConnection { ConnectionString = _connectionString };

    private TCommand CreateCommand() => (TCommand)GetConnection().CreateCommand();

    private IDbCommand CreateOpenCommand(string commandText, CommandType commandType, params IDbDataParameter[] parameters)
    {
        var command = GetCommand(commandText, commandType, parameters);
        if (GetConnection().State != ConnectionState.Open)
            GetConnection().Open();
        return command;
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                if (_transaction != null)
                {
                    RollbackTransaction();
                }

                if (_connection != null)
                {
                    CloseConnection();
                    _connection.Dispose();
                    _connection = default;
                }
            }
        }

        _disposed = true;
    }
    ~Database()
    {
        Dispose(false);
    }
}
