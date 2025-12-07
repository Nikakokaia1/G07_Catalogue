using Catalogue.Shared.Interfaces;
using Catalogue.Shared.Models;
using Db = DatabaseHelper.SqlServer.Database;
using System.Data;

namespace Catalogue.Database.Importer;

internal class DatabaseWriter : IDataWriter<Category>
{
    private readonly string _connectionString;

    public DatabaseWriter(string connectionString)
    {
        _connectionString = connectionString;
    }

    public void WriteData(IEnumerable<Category> data)
    {
        ArgumentNullException.ThrowIfNull(data);

        using var database = new Db(_connectionString); 

        database.BeginTransaction();

        try
        {
            foreach (var category in data)
            {
                ImportProduct(database, category);
            }

            database.CommitTransaction();
        }
        catch
        {
            database.RollbackTransaction();
            throw;
        }
    }

    private void ImportProduct(Db database, Category category)
    {
        foreach (var product in category.Products.Values)
        {
            using var command = database.GetCommand("ImportProductData_SP", CommandType.StoredProcedure,
                database.CreateParameter("@CategoryName", DbType.String, category.Name),
                database.CreateParameter("@CategoryIsActive", DbType.Boolean, category.IsActive),
                database.CreateParameter("@ProductName", DbType.String, product.Name),
                database.CreateParameter("@ProductCode", DbType.String, product.Code),
                database.CreateParameter("@ProductPrice", DbType.Decimal, product.Price),
                database.CreateParameter("@ProductIsActive", DbType.Boolean, product.IsActive)
            );

            command.ExecuteNonQuery();
        }
    }
}