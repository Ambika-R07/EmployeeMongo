using EmployeeMongo.Models;
using EmployeeMongo.Services.Interfaces;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace EmployeeMongo.Services
{
    public class MongoService : IMongoService
    {
        private readonly IMongoCollection<EmployeeProject> _collection;

        public MongoService(IOptions<MongoDBSettings> mongoSettings)
        {
            var client = new MongoClient(mongoSettings.Value.ConnectionString);
            var database = client.GetDatabase(mongoSettings.Value.DatabaseName);
            _collection = database.GetCollection<EmployeeProject>(mongoSettings.Value.CollectionName);
        }

        public async Task InsertAsync(EmployeeProject data)
        {
            await _collection.InsertOneAsync(data);
        }

        public async Task<bool> ReplaceByEmployeeIdAsync(int employeeId, EmployeeProject updated)
        {
            var filter = Builders<EmployeeProject>.Filter.Eq(x => x.EmployeeId, employeeId);
            var result = await _collection.ReplaceOneAsync(filter, updated, new ReplaceOptions { IsUpsert = true });
            return result.IsAcknowledged && result.ModifiedCount > 0;
        }

        public async Task<bool> DeleteByEmployeeIdAsync(int employeeId)
        {
            var result = await _collection.DeleteOneAsync(x => x.EmployeeId == employeeId);
            return result.DeletedCount > 0;
        }

        public async Task<List<EmployeeProject>> GetAllAsync()
        {
            return await _collection.Find(_ => true).ToListAsync();
        }

        public async Task<EmployeeProject?> GetByEmployeeIdAsync(int employeeId)
        {
            var filter = Builders<EmployeeProject>.Filter.Eq(x => x.EmployeeId, employeeId);
            return await _collection.Find(filter).FirstOrDefaultAsync();
        }
    }
}
