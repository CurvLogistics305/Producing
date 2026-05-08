using ProducingAPI.Core.Domain.DTOs.Entities.Offer.Rejection;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Offers.Rejections;
using ProducingAPI.Core.Services.Entities.Interfaces.Offers.Rejections;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Offers.Rejections;

namespace ProducingAPI.Core.Services.Entities.Implementations.Offers.Rejections
{
    //NOTE: E ke lon me repositor jo me servis tinjektum
    public class RejectionService(
        IRejectionRepository rejectionRepository) : IRejectionService
    //IRejectionReasonRepository rejectionReasonRepository
    {
        private readonly IRejectionRepository _rejectionRepository = rejectionRepository;
        //private readonly IRejectionReasonRepository _rejectionReasonRepository = rejectionReasonRepository;

        public async Task<GetRejectionDto> GetRejectionByIdAsync(int rejectionId)
        {
            var rejection = await _rejectionRepository.GetByIdAsync(rejectionId) ??
                            throw new Exception("Rejection not found");

            return new GetRejectionDto
            {
                RejectionId = rejection.RejectionId,
                Message = rejection.Message,
                //RejectionReasonIds = rejection.Reasons.Select(reason => reason.RejectionReasonId).ToList()
            };
        }

        public async Task<List<GetRejectionDto>> GetAllRejectionsAsync()
        {
            var rejections = await _rejectionRepository.GetAllAsync();

            return rejections.Select(rejection => new GetRejectionDto
            {
                RejectionId = rejection.RejectionId,
                Message = rejection.Message,
                //RejectionReasonIds = rejection.Reasons.Select(reason => reason.RejectionReasonId).ToList()
            }).ToList();
        }

        public async Task<int> CreateRejectionAsync(CreateRejectionDto rejectionDto)
        {
            //var reasons = new List<RejectionReason>();
            //foreach (var reasonId in rejectionDto.RejectionReasonIds)
            //{
            //    var reason = await _rejectionReasonRepository.GetByIdAsync(reasonId) ??
            //                 throw new Exception("RejectionReason not found");
            //    reasons.Add(reason);
            //}

            var rejection = new Rejection
            {
                Message = rejectionDto.Message,
                //Reasons = reasons
            };

            await _rejectionRepository.AddAsync(rejection);

            return rejection.RejectionId;
        }

        public async Task UpdateRejectionAsync(int rejectionId, UpdateRejectionDto rejectionDto)
        {
            var rejection = await _rejectionRepository.GetByIdAsync(rejectionId) ??
                            throw new Exception("Rejection not found");

            //var reasons = new List<RejectionReason>();
            //foreach (var reasonId in rejectionDto.RejectionReasonIds)
            //{
            //    var reason = await _rejectionReasonRepository.GetByIdAsync(reasonId) ??
            //                 throw new Exception("RejectionReason not found");
            //    reasons.Add(reason);
            //}

            rejection.Message = rejectionDto.Message;
            //rejection.Reasons = reasons;

            await _rejectionRepository.UpdateAsync(rejection);
        }

        public async Task DeleteRejectionAsync(int rejectionId)
        {
            _ = await _rejectionRepository.GetByIdAsync(rejectionId) ??
                throw new Exception("Rejection not found");

            await _rejectionRepository.DeleteAsync(rejectionId);
        }
    }
}
