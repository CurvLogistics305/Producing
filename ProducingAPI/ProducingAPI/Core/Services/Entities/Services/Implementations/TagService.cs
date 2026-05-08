using ProducingAPI.Core.Domain.DTOs.Entities.Tag;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Tags;
using ProducingAPI.Core.Services.Entities.Interfaces;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities;

namespace ProducingAPI.Core.Services.Entities.Implementations
{
    public class TagService(ITagRepository tagRepository) : ITagService
    {
        private readonly ITagRepository _tagRepository = tagRepository;

        public async Task<GetTagDto> GetTagByIdAsync(int tagId)
        {
            var tag = await _tagRepository.GetByIdAsync(tagId) ??
                throw new Exception("Tag not found");

            return new GetTagDto
            {
                TagId = tag.TagId,
                TagName = tag.TagName,
                TagDescription = tag.TagDescription,
                Type = tag.Type,
                Scope = tag.Scope,
                IsEnabled = tag.IsEnabled
            };
        }

        public async Task<List<GetTagDto>> GetAllTagsAsync()
        {
            var tags = await _tagRepository.GetAllAsync();

            return tags.Select(t => new GetTagDto
            {
                TagId = t.TagId,
                TagName = t.TagName,
                TagDescription = t.TagDescription,
                Type = t.Type,
                Scope = t.Scope,
                IsEnabled = t.IsEnabled
            }).ToList();
        }

        public async Task<int> CreateTagAsync(CreateTagDto tagDto)
        {
            var tag = new Tag
            {
                TagName = tagDto.TagName,
                TagDescription = tagDto.TagDescription,
                Type = tagDto.Type,
                Scope = tagDto.Scope,
                IsEnabled = tagDto.IsEnabled
            };

            await _tagRepository.AddAsync(tag);

            return tag.TagId;
        }

        public async Task UpdateTagAsync(int tagId, UpdateTagDto tagDto)
        {
            var tag = await _tagRepository.GetByIdAsync(tagId) ??
                throw new Exception("Tag not found");

            tag.TagName = tagDto.TagName;
            tag.TagDescription = tagDto.TagDescription;
            tag.Type = tagDto.Type;
            tag.Scope = tagDto.Scope;
            tag.IsEnabled = tagDto.IsEnabled;

            await _tagRepository.UpdateAsync(tag);
        }

        public async Task DeleteTagAsync(int tagId)
        {
            await _tagRepository.DeleteAsync(tagId);
        }
    }
}