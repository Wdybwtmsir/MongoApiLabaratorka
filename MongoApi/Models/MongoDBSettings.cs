namespace SalesAPI.Models
{
    public class MongoDBSettings
    {
        public string ConnectionURI { get; set; } = null!;
        public string DatabaseName { get; set; } = null!;
        public string AssortmentCollectionName { get; set; } = null!;
        public string SalesCollectionName { get; set; } = null!;
    }
}