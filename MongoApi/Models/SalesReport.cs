namespace SalesAPI.Models
{
    public class SalesReport
    {
        public DateTime SaleDate { get; set; }
        public List<SaleRecord> Sales { get; set; } = new();
        public int TotalQuantity { get; set; }
        public decimal TotalCost { get; set; }
    }
}