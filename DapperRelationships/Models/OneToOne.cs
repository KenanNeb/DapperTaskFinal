namespace DapperRelationships.Models
{
    // One to One: every country has exactly one capital (Capitals.CountryId is UNIQUE).
    public class Country
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public Capital? Capital { get; set; }
    }

    public class Capital
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int CountryId { get; set; }
        public Country? Country { get; set; }
    }
}
