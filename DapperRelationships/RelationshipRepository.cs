using System.Data;
using Dapper;
using DapperRelationships.Models;

namespace DapperRelationships
{
    /// <summary>
    /// Reads the three kinds of relationships with Dapper multi-mapping.
    /// Each query returns the columns of the first table, then the columns of the second one;
    /// splitOn tells Dapper at which column the second object starts.
    /// </summary>
    public class RelationshipRepository
    {
        private readonly Func<IDbConnection> _connect;

        public RelationshipRepository(Func<IDbConnection> connect)
        {
            _connect = connect;
        }

        // ---------- One to One ----------

        public List<Country> GetCountriesWithCapitals()
        {
            const string sql = @"
SELECT co.Id, co.Name, ca.Id, ca.Name, ca.CountryId
FROM Countries co
INNER JOIN Capitals ca ON co.Id = ca.CountryId
ORDER BY co.Id";

            using var db = _connect();
            return db.Query<Country, Capital, Country>(sql, (country, capital) =>
            {
                country.Capital = capital;
                capital.Country = country;
                return country;
            }, splitOn: "Id").ToList();
        }

        // ---------- One to Many ----------

        public List<Category> GetCategoriesWithProducts()
        {
            // LEFT JOIN keeps categories that have no products yet.
            const string sql = @"
SELECT c.Id, c.Name, p.Id, p.Name, p.CategoryId
FROM Categories c
LEFT JOIN Products p ON c.Id = p.CategoryId
ORDER BY c.Id, p.Id";

            var categories = new Dictionary<int, Category>();
            using var db = _connect();
            db.Query<Category, Product?, Category>(sql, (category, product) =>
            {
                if (!categories.TryGetValue(category.Id, out var existing))
                    categories.Add(category.Id, existing = category);

                if (product != null)
                {
                    product.Category = existing;
                    existing.Products.Add(product);
                }
                return existing;
            }, splitOn: "Id");
            return categories.Values.ToList();
        }

        public List<Product> GetProductsWithCategory()
        {
            const string sql = @"
SELECT p.Id, p.Name, p.CategoryId, c.Id, c.Name
FROM Products p
INNER JOIN Categories c ON c.Id = p.CategoryId
ORDER BY p.Id";

            var categories = new Dictionary<int, Category>();
            using var db = _connect();
            return db.Query<Product, Category, Product>(sql, (product, category) =>
            {
                if (!categories.TryGetValue(category.Id, out var shared))
                    categories.Add(category.Id, shared = category);
                product.Category = shared;
                shared.Products.Add(product);
                return product;
            }, splitOn: "Id").ToList();
        }

        // ---------- Many to Many ----------

        public List<Author> GetAuthorsWithBooks()
        {
            const string sql = @"
SELECT a.Id, a.Name, b.Id, b.Name, b.Price
FROM Authors a
LEFT JOIN AuthorBook ab ON a.Id = ab.AuthorId
LEFT JOIN Books b ON b.Id = ab.BookId
ORDER BY a.Id, b.Id";

            var authors = new Dictionary<int, Author>();
            var books = new Dictionary<int, Book>();
            using var db = _connect();
            db.Query<Author, Book?, Author>(sql, (author, book) =>
            {
                if (!authors.TryGetValue(author.Id, out var a))
                    authors.Add(author.Id, a = author);

                if (book != null)
                {
                    if (!books.TryGetValue(book.Id, out var b))
                        books.Add(book.Id, b = book);
                    a.Books.Add(b);
                    b.Authors.Add(a);
                }
                return a;
            }, splitOn: "Id");
            return authors.Values.ToList();
        }

        public List<Book> GetBooksWithAuthors()
        {
            const string sql = @"
SELECT b.Id, b.Name, b.Price, a.Id, a.Name
FROM Books b
LEFT JOIN AuthorBook ab ON b.Id = ab.BookId
LEFT JOIN Authors a ON a.Id = ab.AuthorId
ORDER BY b.Id, a.Id";

            var books = new Dictionary<int, Book>();
            var authors = new Dictionary<int, Author>();
            using var db = _connect();
            db.Query<Book, Author?, Book>(sql, (book, author) =>
            {
                if (!books.TryGetValue(book.Id, out var b))
                    books.Add(book.Id, b = book);

                if (author != null)
                {
                    if (!authors.TryGetValue(author.Id, out var a))
                        authors.Add(author.Id, a = author);
                    b.Authors.Add(a);
                    a.Books.Add(b);
                }
                return b;
            }, splitOn: "Id");
            return books.Values.ToList();
        }
    }
}
