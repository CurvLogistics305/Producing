using ProducingAPI.Core.Domain.DTOs.Entities.Contact.Country;

namespace ProducingAPI.Core.Services.Entities.Interfaces.ContactInfo
{
    public interface ICountryService
    {
        Task<GetCountryDto> GetCountryByIdAsync(int countryId);
        Task<IEnumerable<GetCountryDto>> GetAllCountriesAsync();
        Task<int> CreateCountryAsync(CreateCountryDto countryDto);
        Task UpdateCountryAsync(int countryId, UpdateCountryDto countryDto);
        Task DeleteCountryAsync(int countryId);
        Task<IEnumerable<GetCountryDto>> GetCountriesByIdsAsync(List<int> countryIds);

        //Seeder
        Task SeedDefaultCountriesAsync();
    }
}
