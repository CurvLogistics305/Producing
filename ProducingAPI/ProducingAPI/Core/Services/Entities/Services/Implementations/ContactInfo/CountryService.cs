using ProducingAPI.Core.Domain.DTOs.Entities.Contact.Country;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation;
using ProducingAPI.Core.Services.Entities.Interfaces.ContactInfo;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.ContactInfo;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations.ContactInfo
{
    public class CountryService(ICountryRepository countryRepository) : ICountryService
    {
        private readonly ICountryRepository _countryRepository = countryRepository;

        public async Task<GetCountryDto> GetCountryByIdAsync(int countryId)
        {
            var country = await _countryRepository.GetByIdAsync(countryId);

            return country == null
                ? throw new Exception("Country not found")
                : new GetCountryDto
                {
                    CountryId = country.CountryId,
                    CountryName = country.CountryName,
                    CountryCode = country.CountryCode,
                    PhoneCode = country.PhoneCode
                };
        }

        public async Task<IEnumerable<GetCountryDto>> GetAllCountriesAsync()
        {
            var countries = await _countryRepository.GetAllAsync();

            return countries.Select(country => new GetCountryDto
            {
                CountryId = country.CountryId,
                CountryName = country.CountryName,
                CountryCode = country.CountryCode,
                PhoneCode = country.PhoneCode
            });
        }

        public async Task<int> CreateCountryAsync(CreateCountryDto countryDto)
        {
            var country = new Country
            {
                CountryName = countryDto.CountryName,
                CountryCode = countryDto.CountryCode,
                PhoneCode = countryDto.PhoneCode
            };

            await _countryRepository.AddAsync(country);

            return country.CountryId;
        }

        public async Task UpdateCountryAsync(int countryId, UpdateCountryDto countryDto)
        {
            var country = await _countryRepository.GetByIdAsync(countryId);
            if (country != null)
            {
                country.CountryName = countryDto.CountryName;
                country.CountryCode = countryDto.CountryCode;
                country.PhoneCode = countryDto.PhoneCode;

                await _countryRepository.UpdateAsync(country);
            }
        }

        public async Task DeleteCountryAsync(int countryId)
        {
            await _countryRepository.DeleteAsync(countryId);
        }

        public async Task<IEnumerable<GetCountryDto>> GetCountriesByIdsAsync(List<int> countryIds)
        {
            var countries = await _countryRepository.GetCountriesByIds(countryIds);

            return countries.Select(c => new GetCountryDto
            {
                CountryId = c.CountryId,
                CountryCode = c.CountryCode,
                CountryName = c.CountryName,
                PhoneCode = c.PhoneCode
            });
        }


        //Seeder
        public async Task SeedDefaultCountriesAsync()
        {
            var requiredCountries = new List<Country>
            {
                new Country { CountryName = "United States", CountryCode = "US", PhoneCode = "+1" },
                new Country { CountryName = "Latin America", CountryCode = "LATAM", PhoneCode = "+1" },
                new Country { CountryName = "North America", CountryCode = "NA", PhoneCode = "+1" },
                new Country { CountryName = "Mexico", CountryCode = "MX", PhoneCode = "+52" },
                new Country { CountryName = "Brazil", CountryCode = "BR", PhoneCode = "+55" },
                new Country { CountryName = "Peru", CountryCode = "PE", PhoneCode = "+51" },
                new Country { CountryName = "Honduras", CountryCode = "HN", PhoneCode = "+504" },
                new Country { CountryName = "Colombia", CountryCode = "CO", PhoneCode = "+57" },
                new Country { CountryName = "Canada", CountryCode = "CA", PhoneCode = "+1" },
                new Country { CountryName = "Ghana", CountryCode = "GH", PhoneCode = "+233" }
            };

            foreach (var c in requiredCountries)
            {
                var exists = await _countryRepository.ExistsAsync(x => x.CountryCode == c.CountryCode);
                if (!exists)
                    await _countryRepository.AddAsync(c);
            }
        }
    }
}
