using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ArticleService.Models
{
    public class Vote
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string ArticleId { get; set; }

        public int UserId { get; set; }

        public int Value { get; set; }   // +1 (Upvote) or -1 (Downvote)
    }
}
