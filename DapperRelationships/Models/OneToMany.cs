namespace DapperRelationships.Models
{
    // One to Many: a category has many products, a product has one category.
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public List<Product> Products { get; set; } = new();
    }

    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}
