
using MongoDB.Bson.Serialization.Attributes;

namespace SalesAPI.Models
{
    public class SaleRecord
    {
        public int Id { get; set; }
        public int ItemNumber { get; set; }
        public DateTime SaleDate { get; set; }
        public string ProductCode { get; set; } = null!;
        public string ProductName { get; set; } = null!;
        public int Quantity { get; set; }
        public decimal TotalCost { get; set; }
    }
}