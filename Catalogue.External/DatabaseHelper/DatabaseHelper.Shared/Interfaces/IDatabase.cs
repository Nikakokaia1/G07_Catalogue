using System.Data;

namespace DatabaseHelper.Shared.Interfaces;

public interface IDatabase<out TConnection, out TCommand, out TDataReader> : IDisposable
    where TConnection : IDbConnection, new()
    where TCommand : IDbCommand
    where TDataReader : IDataReader
{
    TConnection GetConnection();

    TCommand GetCommand(string commandText, CommandType commandType, params IDbDataParameter[] parameters);
    TCommand GetCommand(string commandText, params IDbDataParameter[] parameters);
 
    int ExecuteNonQuery(string commandText, CommandType commandType, params IDbDataParameter[] parameters);
    int ExecuteNonQuery(string commandText, params IDbDataParameter[] parameters);
 
    object? ExecuteScalar(string commandText, CommandType commandType, params IDbDataParameter[] parameters);
    object? ExecuteScalar(string commandText, params IDbDataParameter[] parameters);
  
    TDataReader ExecuteReader(string commandText, CommandType commandType, params IDbDataParameter[] parameters);
    TDataReader ExecuteReader(string commandText, params IDbDataParameter[] parameters);
   
    void BeginTransaction();
    void CommitTransaction();
    void RollbackTransaction();
}