using ProducingAPI.Core.Domain.DTOs.Entities.Tag;

namespace ProducingAPI.Core.Services.Entities.Interfaces
{
    public interface ITagService
    {
        Task<List<GetTagDto>> GetAllTagsAsync();
        Task<GetTagDto> GetTagByIdAsync(int tagId);
        Task<int> CreateTagAsync(CreateTagDto tagDto);
        Task UpdateTagAsync(int tagId, UpdateTagDto tagDto);
        Task DeleteTagAsync(int tagId);
    }
}
