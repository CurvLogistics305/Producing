using ProducingAPI.Core.Domain.DTOs.Entities.Products.FreightClass;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Products
{
    public interface IFreightClassService
    {
        Task<int> CreateFreightClassAsync(CreateFreightClassDto freightClassDto);
        Task DeleteFreightClassAsync(int freightClassId);
        Task<List<GetFreightClassDto>> GetAllFreightClassesAsync();
        Task<GetFreightClassDto> GetFreightClassByIdAsync(int freightClassId);
        Task UpdateFreightClassAsync(int freightClassId, UpdateFreightClassDto freightClassDto);
    }
}
