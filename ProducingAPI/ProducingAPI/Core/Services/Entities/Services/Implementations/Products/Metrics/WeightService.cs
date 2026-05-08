using ProducingAPI.Core.Domain.DTOs.Entities.Products.Metrics.Weight;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.Metrics;
using ProducingAPI.Core.Services.Entities.Interfaces.Products.Metrics;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products.Metrics;

namespace ProducingAPI.Core.Services.Entities.Implementations.Products.Metrics
{
    public class WeightService(IWeightRepository weightRepository) : IWeightService
    {
        private readonly IWeightRepository _weightRepository = weightRepository;

        public async Task<GetWeightDto> GetWeightByIdAsync(int weightId)
        {
            var weight = await _weightRepository.GetByIdAsync(weightId);

            return weight == null
                ? throw new Exception("Weight not found")
                : new GetWeightDto
                {
                    WeightId = weight.WeightId,
                    WeightType = weight.WeightType,
                    Net = weight.Net,
                    Gross = weight.Gross,
                    Unit = weight.Unit,
                    Amount = weight.Amount
                };
        }

        public async Task<List<GetWeightDto>> GetAllWeightsAsync()
        {
            var weights = await _weightRepository.GetAllAsync();

            return [.. weights.Select(w => new GetWeightDto
            {
                WeightId = w.WeightId,
                WeightType = w.WeightType,
                Net = w.Net,
                Gross = w.Gross,
                Unit = w.Unit,
                Amount = w.Amount
            })];
        }

        public async Task<int> CreateWeightAsync(CreateWeightDto weightDto)
        {
            var weight = new Weight
            {
                WeightType = weightDto.WeightType,
                Net = weightDto.Net,
                Gross = weightDto.Gross,
                Unit = weightDto.Unit,
                //NOTE: kqyr a osht qysh tvyn a me hek 
                Amount = CalculateAmount(weightDto.Net, weightDto.Gross)  // Example business logic for calculating amount
            };

            await _weightRepository.AddAsync(weight);
            return weight.WeightId;
        }

        public async Task UpdateWeightAsync(int weightId, UpdateWeightDto weightDto)
        {
            var weight = await _weightRepository.GetByIdAsync(weightId) ??
                throw new Exception("Weight not found");

            weight.WeightType = weightDto.WeightType;
            weight.Net = weightDto.Net;
            weight.Gross = weightDto.Gross;
            weight.Unit = weightDto.Unit;
            //NOTE: kqyr a osht qysh tvyn a me hek 
            weight.Amount = CalculateAmount(weightDto.Net, weightDto.Gross);  // Recalculate amount if necessary

            await _weightRepository.UpdateAsync(weight);
        }

        public async Task DeleteWeightAsync(int weightId)
        {
            await _weightRepository.DeleteAsync(weightId);
        }

        private static double CalculateAmount(decimal net, decimal gross)
        {
            // Example of some business logic to calculate the Amount field
            return (double)(gross - net);
        }
    }
}
