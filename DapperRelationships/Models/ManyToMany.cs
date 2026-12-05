namespace DapperRelationships.Models
{
    // Many to Many: authors and books are linked through the AuthorBook table.
    public class Author
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public List<Book> Books { get; set; } = new();
    }

    public class Book
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
        public List<Author> Authors { get; set; } = new();
    }
}
