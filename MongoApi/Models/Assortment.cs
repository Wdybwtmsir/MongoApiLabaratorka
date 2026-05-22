using MongoDB.Bson.Serialization.Attributes;

namespace SalesAPI.Models
{
    public class Assortment
    {
        public int Id { get; set; }
        public int ItemNumber { get; set; }
        public string ProductCode { get; set; } = null!;
        public string ProductName { get; set; } = null!;
        public decimal Price { get; set; }
    }
}