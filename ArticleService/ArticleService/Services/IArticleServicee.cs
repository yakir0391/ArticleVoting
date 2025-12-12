using ArticleService.DTOs;
using ArticleService.Models;
using MassTransit.Internals.GraphValidation;

namespace ArticleService.Services
{
    public interface IArticleServicee
    {
        Task<ArticleDto> CreateArticleAsync(CreateArticleDto dto, int authorId);
        Task<List<ArticleDto>> GetAllArticleAsync();
        Task<bool> VoteAsync(string articleId, int userId, int value);

        Task DeleteArticlesByUserIdAsync(int userId);

        Task<ArticleDto> GetArticleByIdAsync(string id);

        Task<bool> DeleteArticlesByIdAsync(string articleId, int userId);
    }
}
