using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Weather_App_Backend.Models
{
    public class RecentCity
    {
        [BsonId]
        public ObjectId Id { get; set; }

        public string UserId { get; set; }
        public string City { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}
