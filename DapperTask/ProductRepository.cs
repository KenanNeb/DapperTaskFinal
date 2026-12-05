using Dapper;
using System.Data;
using Microsoft.Data.SqlClient;

namespace DapperTask
{
    /// <summary>All database access for the Products table, done with Dapper.</summary>
    public class ProductRepository
    {
        private readonly string _connectionString;

        public ProductRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        private IDbConnection Open() => new SqlConnection(_connectionString);

        // The table column is called OrignCountry; it is mapped to Product.Country with an alias.
        public List<Product> GetAll()
        {
            using var db = Open();
            return db.Query<Product>(
                "SELECT Id, Name, OrignCountry AS Country, Cost FROM Products ORDER BY Id").ToList();
        }

        public Product Add(Product product)
        {
            using var db = Open();
            product.Id = db.QuerySingle<int>(
                "INSERT INTO Products (Name, OrignCountry, Cost) OUTPUT INSERTED.Id VALUES (@Name, @Country, @Cost)",
                product);
            return product;
        }

        public bool Update(Product product)
        {
            using var db = Open();
            return db.Execute(
                "UPDATE Products SET Name = @Name, OrignCountry = @Country, Cost = @Cost WHERE Id = @Id",
                product) == 1;
        }

        public bool Remove(int id)
        {
            using var db = Open();
            return db.Execute("DELETE FROM Products WHERE Id = @Id", new { Id = id }) == 1;
        }
    }
}
