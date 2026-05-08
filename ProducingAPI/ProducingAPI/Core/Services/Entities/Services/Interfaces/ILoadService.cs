using ProducingAPI.Core.Domain.DTOs.Entities.Load;

namespace ProducingAPI.Core.Services.Entities.Interfaces
{
    public interface ILoadService
    {
        Task<List<GetLoadDto>> GetAllLoadsAsync();
        Task<GetLoadDto> GetLoadByIdAsync(string loadId);
        Task<string> CreateLoadAsync(CreateLoadDto loadDto);
        Task UpdateLoadAsync(string loadId, UpdateLoadDto loadDto);
        Task DeleteLoadAsync(string loadId);
    }
}
