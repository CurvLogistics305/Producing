using ProducingAPI.Core.Domain.DTOs.Entities.Comment;
using ProducingAPI.Core.Domain.Entities.BusinessEntity;
using ProducingAPI.Core.Services.Entities.Interfaces;
using ProducingAPI.Core.Services.Entities.Services.Interfaces;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities;

namespace ProducingAPI.Core.Services.Entities.Implementations
{
    public class CommentService(ICommentRepository commentRepository,
            IUserService userService) : ICommentService
    {
        private readonly ICommentRepository _commentRepository = commentRepository;
        private readonly IUserService _userService = userService;

        public async Task<GetCommentDto> GetCommentByIdAsync(int commentId)
        {
            var comment = await _commentRepository.GetByIdAsync(commentId) ??
                throw new Exception("Comment not found");

            return new GetCommentDto
            {
                CommentId = comment.CommentId,
                UserId = comment.UserId,
                Message = comment.Message,
                IsPrivate = comment.IsPrivate,
                Posted = comment.Posted,
                Edited = comment.Edited
            };
        }

        public async Task<List<GetCommentDto>> GetAllCommentsAsync()
        {
            var comments = await _commentRepository.GetAllAsync();

            return comments.Select(c => new GetCommentDto
            {
                CommentId = c.CommentId,
                UserId = c.UserId,
                Message = c.Message,
                IsPrivate = c.IsPrivate,
                Posted = c.Posted,
                Edited = c.Edited
            }).ToList();
        }

        public async Task<int> CreateCommentAsync(CreateCommentDto commentDto)
        {
            var user = await _userService.GetUserByIdAsync(commentDto.UserId) ??
                throw new Exception("User not found");

            var comment = new Comment
            {
                UserId = commentDto.UserId,
                Message = commentDto.Message,
                IsPrivate = commentDto.IsPrivate,
                Posted = DateTime.UtcNow
            };

            await _commentRepository.AddAsync(comment);

            return comment.CommentId;
        }

        public async Task UpdateCommentAsync(int commentId, UpdateCommentDto commentDto)
        {
            var comment = await _commentRepository.GetByIdAsync(commentId) ??
                throw new Exception("Comment not found");

            comment.Message = commentDto.Message;
            comment.IsPrivate = commentDto.IsPrivate;
            comment.Edited = DateTime.UtcNow;

            await _commentRepository.UpdateAsync(comment);
        }

        public async Task DeleteCommentAsync(int commentId)
        {
            await _commentRepository.DeleteAsync(commentId);
        }
    }
}
