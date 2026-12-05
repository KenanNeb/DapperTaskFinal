using System.Data;
using Dapper;
using DapperRelationships;
using Microsoft.Data.Sqlite;
using Xunit;

// Same tables and data as Database/DapperRelationships.sql, in an in-memory SQLite database.
public class RelationshipRepositoryTests : IDisposable
{
    private readonly SqliteConnection _keepAlive;
    private readonly RelationshipRepository _repo;

    public RelationshipRepositoryTests()
    {
        var cs = $"Data Source=test{Guid.NewGuid():N};Mode=Memory;Cache=Shared";
        _keepAlive = new SqliteConnection(cs);
        _keepAlive.Open();
        _keepAlive.Execute(@"
CREATE TABLE Countries(Id INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT);
CREATE TABLE Capitals(Id INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT, CountryId INT UNIQUE REFERENCES Countries(Id));
INSERT INTO Countries(Name) VALUES ('Azerbaijan'),('Turkey'),('Norway');
INSERT INTO Capitals(Name, CountryId) VALUES ('Baku',1),('Ankara',2),('Oslo',3);

CREATE TABLE Categories(Id INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT);
CREATE TABLE Products(Id INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT, CategoryId INT REFERENCES Categories(Id));
INSERT INTO Categories(Name) VALUES ('Phone'),('Notebook'),('Tablet');
INSERT INTO Products(Name, CategoryId) VALUES ('Samsung A51',1),('Mi 8',1),('Iphone 13',1),('HP',2),('Asus',2);

CREATE TABLE Authors(Id INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT);
CREATE TABLE Books(Id INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT, Price NUMERIC);
CREATE TABLE AuthorBook(AuthorId INT REFERENCES Authors(Id), BookId INT REFERENCES Books(Id), PRIMARY KEY(AuthorId, BookId));
INSERT INTO Authors(Name) VALUES ('Ebdul'),('Nicat'),('Samir'),('Leyla');
INSERT INTO Books(Name, Price) VALUES ('Balıkçı ve Oğlu',10),('Hayvan Çiftliği',12),('Şeker Portakalı',15),('Gurur ve Önyargı',27),('Camdaki Kız',22);
INSERT INTO AuthorBook VALUES (1,1),(1,2),(2,2),(2,3),(3,4),(3,5);");
        _repo = new RelationshipRepository(() => new SqliteConnection(cs));
    }

    public void Dispose() => _keepAlive.Dispose();

    [Fact]
    public void OneToOne_each_country_has_its_capital()
    {
        var countries = _repo.GetCountriesWithCapitals();

        Assert.Equal(new[] { "Azerbaijan", "Turkey", "Norway" }, countries.Select(c => c.Name));
        Assert.Equal(new[] { "Baku", "Ankara", "Oslo" }, countries.Select(c => c.Capital!.Name));
        Assert.All(countries, c => Assert.Same(c, c.Capital!.Country));
        Assert.All(countries, c => Assert.Equal(c.Id, c.Capital!.CountryId));
    }

    [Fact]
    public void OneToMany_categories_hold_their_products_and_empty_category_is_kept()
    {
        var categories = _repo.GetCategoriesWithProducts();

        Assert.Equal(new[] { "Phone", "Notebook", "Tablet" }, categories.Select(c => c.Name));
        Assert.Equal(new[] { "Samsung A51", "Mi 8", "Iphone 13" }, categories[0].Products.Select(p => p.Name));
        Assert.Equal(new[] { "HP", "Asus" }, categories[1].Products.Select(p => p.Name));
        Assert.Empty(categories[2].Products);
        Assert.All(categories, c => Assert.All(c.Products, p => Assert.Same(c, p.Category)));
    }

    [Fact]
    public void OneToMany_each_product_knows_its_category()
    {
        var products = _repo.GetProductsWithCategory();

        Assert.Equal(5, products.Count);
        Assert.Equal("Notebook", products.Single(p => p.Name == "HP").Category!.Name);
        Assert.Equal("Phone", products.Single(p => p.Name == "Mi 8").Category!.Name);
        // products of the same category share one Category object
        Assert.Same(products[0].Category, products[1].Category);
    }

    [Fact]
    public void ManyToMany_authors_hold_their_books_and_author_without_books_is_kept()
    {
        var authors = _repo.GetAuthorsWithBooks();

        Assert.Equal(new[] { "Ebdul", "Nicat", "Samir", "Leyla" }, authors.Select(a => a.Name));
        Assert.Equal(new[] { "Balıkçı ve Oğlu", "Hayvan Çiftliği" }, authors[0].Books.Select(b => b.Name));
        Assert.Equal(new[] { "Hayvan Çiftliği", "Şeker Portakalı" }, authors[1].Books.Select(b => b.Name));
        Assert.Equal(new[] { 27m, 22m }, authors[2].Books.Select(b => b.Price));
        Assert.Empty(authors[3].Books);
        // a book written by two authors is the same object in both lists
        Assert.Same(authors[0].Books[1], authors[1].Books[0]);
    }

    [Fact]
    public void ManyToMany_books_hold_their_authors()
    {
        var books = _repo.GetBooksWithAuthors();

        Assert.Equal(5, books.Count);
        Assert.Equal(new[] { "Ebdul", "Nicat" }, books.Single(b => b.Name == "Hayvan Çiftliği").Authors.Select(a => a.Name));
        Assert.Equal(new[] { "Samir" }, books.Single(b => b.Name == "Camdaki Kız").Authors.Select(a => a.Name));
    }
}
