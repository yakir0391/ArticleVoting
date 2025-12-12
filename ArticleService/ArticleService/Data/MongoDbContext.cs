using ArticleService.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace ArticleService.Data
{
    public class MongoDbContext
    {
        public IMongoCollection<Article> Articles { get; }
        public IMongoCollection<Vote> Votes { get; }

        public MongoDbContext(IOptions<MongoDbSettings> settings)
        {
            var client = new MongoClient(settings.Value.ConnectionString);
            var database = client.GetDatabase(settings.Value.DatabaseName);

            Articles = database.GetCollection<Article>(settings.Value.ArticlesCollection);
            Votes = database.GetCollection<Vote>(settings.Value.VotesCollection);
        }
    }

    public class MongoDbSettings
    {
        public string ConnectionString { get; set; }
        public string DatabaseName { get; set; }
        public string ArticlesCollection { get; set; }
        public string VotesCollection { get; set; }
    }
}
