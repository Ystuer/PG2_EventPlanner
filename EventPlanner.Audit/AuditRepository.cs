using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace EventPlanner.Audit
{
    public class AuditRepository : IAuditRepository
    {
        private readonly MongoClient _mongoClient;
        private readonly IMongoDatabase _database;
        private readonly IMongoCollection<AuditLog> _collection;

        public AuditRepository()
        {
            _mongoClient = new MongoClient("mongodb://localhost:27017");
            var databaseNameExists = _mongoClient.ListDatabaseNames().ToList().Contains("eventplanner");
            if (!databaseNameExists) throw new Exception();
            _database = _mongoClient.GetDatabase("eventplanner");

            var collectionNameExists = _database.ListCollectionNames().ToList().Contains("audit");
            if (!collectionNameExists) throw new Exception();
            _collection = _database.GetCollection<AuditLog>("audit");
        }

        public async Task<List<AuditLog>> GetAuditResultsAsync(string? operation, string? entity)
        {
            var filter = Builders<AuditLog>.Filter.Empty;

            if (operation != null) filter &= Builders<AuditLog>.Filter.Eq(a => a.Operation, operation);
            if (entity != null) filter &= Builders<AuditLog>.Filter.Eq(a => a.Entity, entity);

            return await _collection.Find(filter).SortByDescending(x => x.Datum).ToListAsync();
        }

        public async Task LogCreateAsync<T>(string entity, int entityId, T newValues)
        {
            var log = new AuditLog
            {
                Datum = DateTime.Now,
                Entity = entity,
                EntityId = entityId,
                Operation = "Create",

                NewValues = JsonSerializer.Serialize(newValues)
            };

            await _collection.InsertOneAsync(log);
        }

        public async Task LogDeleteAsync<T>(string entity, int entityId, T oldValues)
        {
            var log = new AuditLog
            {
                Datum = DateTime.Now,
                Entity = entity,
                EntityId = entityId,
                Operation = "Delete",

                OldValues = JsonSerializer.Serialize(oldValues)
            };

            await _collection.InsertOneAsync(log);
        }

        public async Task LogReadAsync<T>(string entity, int entityId, T values)
        {
            var log = new AuditLog
            {
                Datum = DateTime.Now,
                Entity = entity,
                EntityId = entityId,
                Operation = "Read",

                NewValues = JsonSerializer.Serialize(values)
            };

            await _collection.InsertOneAsync(log);
        }

        public async Task LogUpdateAsync<T>(string entity, int entityId, T oldValues, T newValues)
        {
            var log = new AuditLog
            {
                Datum = DateTime.Now,
                Entity = entity,
                EntityId = entityId,
                Operation = "Update",

                OldValues = JsonSerializer.Serialize(oldValues),
                NewValues = JsonSerializer.Serialize(newValues)
            };

            await _collection.InsertOneAsync(log);
        }
    }
}
