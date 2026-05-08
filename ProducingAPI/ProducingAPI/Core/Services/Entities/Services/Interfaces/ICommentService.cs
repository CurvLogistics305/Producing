using ProducingAPI.Core.Domain.DTOs.Entities.Comment;

namespace ProducingAPI.Core.Services.Entities.Interfaces
{
    public interface ICommentService
    {
        Task<List<GetCommentDto>> GetAllCommentsAsync();
        Task<GetCommentDto> GetCommentByIdAsync(int commentId);
        Task<int> CreateCommentAsync(CreateCommentDto commentDto);
        Task UpdateCommentAsync(int commentId, UpdateCommentDto commentDto);
        Task DeleteCommentAsync(int commentId);
    }
}
