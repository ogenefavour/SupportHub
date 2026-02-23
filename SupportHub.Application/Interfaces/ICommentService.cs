using SupportHub.Domain.Entities;

namespace SupportHub.Application.Interfaces
{
    public interface ICommentService
    {
        Task<Comment> CreateAsync(Comment comment);
        Task<Comment?> GetByIdAsync(int id);
        Task<IEnumerable<Comment>> GetAllAsync();
        Task<Comment> UpdateAsync(int id, Comment comment);
        Task DeleteAsync(int id);
    }
}