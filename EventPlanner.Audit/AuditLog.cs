using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace EventPlanner.Audit
{
    public class AuditLog
    {
        public ObjectId _id { get; set; }

        public DateTime Datum { get; set; }
        public string Entity { get; set; } = string.Empty;
        public int EntityId { get; set; }
        public string Operation { get; set; } = string.Empty;

        public string? OldValues { get; set; }
        public string? NewValues { get; set; }
    }
}
