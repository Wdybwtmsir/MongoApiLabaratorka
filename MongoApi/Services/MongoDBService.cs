using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using SalesAPI.Models;

namespace SalesAPI.Services
{
    public class MongoDBService
    {
        private readonly IMongoCollection<Assortment> _assortmentCollection;
        private readonly IMongoCollection<SaleRecord> _salesCollection;

        public MongoDBService(IOptions<MongoDBSettings> mongoDBSettings)
        {
            MongoClient client = new MongoClient(mongoDBSettings.Value.ConnectionURI);
            IMongoDatabase database = client.GetDatabase(mongoDBSettings.Value.DatabaseName);

            _assortmentCollection = database.GetCollection<Assortment>(mongoDBSettings.Value.AssortmentCollectionName);
            _salesCollection = database.GetCollection<SaleRecord>(mongoDBSettings.Value.SalesCollectionName);
        }

        public async Task<List<Assortment>> GetAssortmentAsync()
        {
            return await _assortmentCollection.Find(new BsonDocument()).ToListAsync();
        }

        public async Task CreateAssortmentAsync(Assortment assortment)
        {
            await _assortmentCollection.InsertOneAsync(assortment);
        }

        public async Task CreateMultipleAssortmentAsync(List<Assortment> assortments)
        {
            await _assortmentCollection.InsertManyAsync(assortments);
        }

        public async Task<List<SaleRecord>> GetAllSalesAsync()
        {
            return await _salesCollection.Find(new BsonDocument()).ToListAsync();
        }

        public async Task CreateSaleAsync(SaleRecord sale)
        {
            await _salesCollection.InsertOneAsync(sale);
        }

        public async Task CreateMultipleSalesAsync(List<SaleRecord> sales)
        {
            await _salesCollection.InsertManyAsync(sales);
        }

        public async Task<List<SaleRecord>> GetSalesByDateAsync(DateTime date)
        {
            var startDate = date.Date;
            var endDate = startDate.AddDays(1);

            var filter = Builders<SaleRecord>.Filter.And(
                Builders<SaleRecord>.Filter.Gte(s => s.SaleDate, startDate),
                Builders<SaleRecord>.Filter.Lt(s => s.SaleDate, endDate)
            );

            return await _salesCollection.Find(filter).ToListAsync();
        }

        public async Task<SalesReport> GetSalesReportByDateAsync(DateTime date)
        {
            var sales = await GetSalesByDateAsync(date);

            var report = new SalesReport
            {
                SaleDate = date.Date,
                Sales = sales,
                TotalQuantity = sales.Sum(s => s.Quantity),
                TotalCost = sales.Sum(s => s.TotalCost)
            };

            return report;
        }

        public async Task<List<DateTime>> GetUniqueSaleDatesAsync()
        {
            var allSales = await GetAllSalesAsync();
            return allSales.Select(s => s.SaleDate.Date).Distinct().OrderBy(d => d).ToList();
        }

        public async Task ClearAssortmentAsync()
        {
            await _assortmentCollection.DeleteManyAsync(new BsonDocument());
        }

        public async Task ClearSalesAsync()
        {
            await _salesCollection.DeleteManyAsync(new BsonDocument());
        }
    }
}