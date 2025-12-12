using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ArticleService.Models
{
    public class Article
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public int AuthorId { get; set; }

        public string Title { get; set; }

        public string Content { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int Upvotes { get; set; } = 0;

        public int Downvotes { get; set; } = 0;
    }
}
