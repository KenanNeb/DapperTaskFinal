using DapperRelationships;
using Microsoft.Data.SqlClient;

// Change the server name if yours is different (for example .\SQLEXPRESS),
// or pass a full connection string as the first argument.
var connectionString = args.Length > 0
    ? args[0]
    : @"Data Source=.;Initial Catalog=DapperRelationships;Integrated Security=True;TrustServerCertificate=True;";

var repo = new RelationshipRepository(() => new SqlConnection(connectionString));

Console.WriteLine("=== One to One: Countries and Capitals ===");
foreach (var country in repo.GetCountriesWithCapitals())
    Console.WriteLine($"{country.Name} -> {country.Capital?.Name}");

Console.WriteLine();
Console.WriteLine("=== One to Many: Categories and Products ===");
foreach (var category in repo.GetCategoriesWithProducts())
    Console.WriteLine($"{category.Name}: {string.Join(", ", category.Products.Select(p => p.Name))}");

Console.WriteLine();
Console.WriteLine("=== One to Many: Products and their Category ===");
foreach (var product in repo.GetProductsWithCategory())
    Console.WriteLine($"{product.Name} ({product.Category?.Name})");

Console.WriteLine();
Console.WriteLine("=== Many to Many: Authors and Books ===");
foreach (var author in repo.GetAuthorsWithBooks())
    Console.WriteLine($"{author.Name}: {string.Join(", ", author.Books.Select(b => $"{b.Name} ({b.Price} AZN)"))}");

Console.WriteLine();
Console.WriteLine("=== Many to Many: Books and Authors ===");
foreach (var book in repo.GetBooksWithAuthors())
    Console.WriteLine($"{book.Name}: {string.Join(", ", book.Authors.Select(a => a.Name))}");
