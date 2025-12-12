using ArticleService.Data;
using ArticleService.DTOs;
using ArticleService.Models;
using MongoDB.Driver;
using StackExchange.Redis;
using System.Text.Json;

namespace ArticleService.Services
{
    public class ArticleServicee : IArticleServicee
    {
        private MongoDbContext _db;
        private IDatabase _redis;
        public ArticleServicee(MongoDbContext db, IConnectionMultiplexer redis)
        {
            _db = db;
            _redis = redis.GetDatabase();
        }

        public async Task<ArticleDto> CreateArticleAsync(CreateArticleDto dto, int authorId)
        {
            Article article = new Article
            {
                AuthorId = authorId,
                Title = dto.Title,
                Content = dto.Content
            };

            await _db.Articles.InsertOneAsync(article);

            ArticleDto articleDto = new ArticleDto
            {
                Id = article.Id,
                UserId = article.AuthorId,
                Title = article.Title,
                Content = article.Content,
                Upvotes = article.Upvotes,
                Downvotes = article.Downvotes,
                CreatedAt = article.CreatedAt
            };

            return articleDto;
        }

        public async Task<List<ArticleDto>> GetAllArticleAsync()
        {
            List<ArticleDto> articleDtos = new List<ArticleDto>();
            List<Article> articles = await _db.Articles.Find(_ => true).ToListAsync();

            foreach (var article in articles)
            {
                articleDtos.Add(new ArticleDto
                {
                    Id = article.Id,
                    UserId = article.AuthorId,
                    Title = article.Title,
                    Content = article.Content,
                    Upvotes = article.Upvotes,
                    Downvotes = article.Downvotes,
                    CreatedAt = article.CreatedAt
                });
            }

            return articleDtos;
        }

        public async Task<bool> VoteAsync(string articleId, int userId, int value)
        {
            Article article = await _db.Articles.Find(a => a.Id == articleId).SingleOrDefaultAsync();

            if (article == null)
            {
                return false;
            }

            if (value != 1 && value != -1)
            {
                return false;
            }

            var existingVote = await _db.Votes.Find(v => v.ArticleId == articleId && v.UserId == userId).FirstOrDefaultAsync();

            if (existingVote != null)
            {
                return false;
            }

            Vote vote = new Vote
            {
                ArticleId = articleId,
                UserId = userId,
                Value = value
            };

            await _db.Votes.InsertOneAsync(vote);

            var update = value == 1
                ? Builders<Article>.Update.Inc(a => a.Upvotes, 1)
                : Builders<Article>.Update.Inc(a => a.Downvotes, 1);

            await _db.Articles.UpdateOneAsync(a => a.Id == articleId, update);

            return true;
        }

        public async Task DeleteArticlesByUserIdAsync(int userId)
        {
            await _db.Articles.DeleteManyAsync(a => a.AuthorId == userId);
            await _db.Votes.DeleteManyAsync(v => v.UserId == userId);
        }

        public async Task<ArticleDto?> GetArticleByIdAsync(string id)
        {
            var cachedKey = $"article:{id}";

            string cachedArticle = await _redis.StringGetAsync(cachedKey);

            if (!string.IsNullOrEmpty(cachedArticle))
            {
                Console.WriteLine("Cache hit for article " + id);
                return JsonSerializer.Deserialize<ArticleDto>(cachedArticle);
            }

            Article article = await _db.Articles.Find(a => a.Id == id).FirstOrDefaultAsync();

            if (article == null)
            {
                return null;
            }

            ArticleDto articleDto = new ArticleDto
            {
                Id = article.Id,
                UserId = article.AuthorId,
                Title = article.Title,
                Content = article.Content,
                Upvotes = article.Upvotes,
                Downvotes = article.Downvotes,
                CreatedAt = article.CreatedAt
            };

            await _redis.StringSetAsync(cachedKey, JsonSerializer.Serialize(articleDto), TimeSpan.FromMinutes(10));

            return articleDto;
        }

        public async Task<bool> DeleteArticlesByIdAsync(string articleId, int userId)
        {
            var article = await _db.Articles.FindAsync(a => a.Id == articleId && a.AuthorId == userId).Result.FirstOrDefaultAsync();
            if (article == null)
            {
                return false;
            }
            
            await _db.Articles.DeleteOneAsync(a => a.Id == articleId && a.AuthorId == userId);
            await _db.Votes.DeleteManyAsync(v => v.ArticleId == articleId);

            return true;
        }
    }
}
