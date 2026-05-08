using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.ModeInfo;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments;
using ProducingAPI.Core.Services.Entities.Interfaces.Payments;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments;

namespace ProducingAPI.Core.Services.Entities.Implementations.Shipments
{
    public class ModeInfoService(
            IModeInfoRepository modeInfoRepository,
            ISteamShipLineService steamShipLineService,
            IIntegrationMetadataService integrationMetadataService,
            IPaymentTermService paymentTermService,
            ITotalSegmentValueService totalSegmentValueService) : IModeInfoService
    {
        private readonly IModeInfoRepository _modeInfoRepository = modeInfoRepository;
        private readonly ISteamShipLineService _steamShipLineService = steamShipLineService;
        private readonly IIntegrationMetadataService _integrationMetadataService = integrationMetadataService;
        private readonly IPaymentTermService _paymentTermService = paymentTermService;
        private readonly ITotalSegmentValueService _totalSegmentValueService = totalSegmentValueService;

        public async Task<GetModeInfoDto> GetModeInfoByIdAsync(int modeInfoId)
        {
            var modeInfo = await _modeInfoRepository.GetByIdAsync(modeInfoId);

            return modeInfo == null
                ? throw new Exception("ModeInfo not found")
                : new GetModeInfoDto
                {
                    ModeInfoId = modeInfo.ModeInfoId,
                    SegmentId = modeInfo.SegmentId,
                    ContainerNumber = modeInfo.ContainerNumber,
                    BookingNumber = modeInfo.BookingNumber,
                    Mode = modeInfo.Mode,
                    ServiceType = modeInfo.ServiceType,
                    MasterBillOfLading = modeInfo.MasterBillOfLading,
                    TotalLinearFeet = modeInfo.TotalLinearFeet,
                    SteamShipLineId = modeInfo.SteampShipLineId,
                    IntegrationMetadataId = modeInfo.IntegrationMetadataId,
                    PaymentTermId = modeInfo.PaymentTermId,
                    TotalSegmentValueId = modeInfo.TotalSegmentValueId
                    //NOTE: nese qitet ModeInfoId te Hold, kthehu qetu
                    //,
                    //HoldIds = modeInfo.Holds.Select(h => new GetHoldDto
                    //{
                    //// Mapping logic for holds
                    //}).ToList()
                };
        }

        public async Task<List<GetModeInfoDto>> GetAllModeInfosAsync()
        {
            var modeInfos = await _modeInfoRepository.GetAllAsync();

            return modeInfos.Select(mi => new GetModeInfoDto
            {
                ModeInfoId = mi.ModeInfoId,
                SegmentId = mi.SegmentId,
                ContainerNumber = mi.ContainerNumber,
                BookingNumber = mi.BookingNumber,
                Mode = mi.Mode,
                ServiceType = mi.ServiceType,
                MasterBillOfLading = mi.MasterBillOfLading,
                TotalLinearFeet = mi.TotalLinearFeet,
                SteamShipLineId = mi.SteampShipLineId,
                IntegrationMetadataId = mi.IntegrationMetadataId,
                PaymentTermId = mi.PaymentTermId,
                TotalSegmentValueId = mi.TotalSegmentValueId
                //NOTE: nese qitet ModeInfoId te Hold, kthehu qetu
                //,
                //HoldIds = modeInfo.Holds.Select(h => new GetHoldDto
                //{
                //// Mapping logic for holds
                //}).ToList()
            }).ToList();
        }

        public async Task<int> CreateModeInfoAsync(CreateModeInfoDto modeInfoDto)
        {
            var steamShipLine = await _steamShipLineService.GetSteamShipLineByIdAsync(modeInfoDto.SteampShipLineId);
            var integrationMetadata = await _integrationMetadataService.GetIntegrationMetadataByIdAsync(modeInfoDto.IntegrationMetadataId);
            var paymentTerm = await _paymentTermService.GetPaymentTermByIdAsync(modeInfoDto.PaymentTermId);
            var totalSegmentValue = await _totalSegmentValueService.GetTotalSegmentValueByIdAsync(modeInfoDto.TotalSegmentValueId);

            if (steamShipLine == null || integrationMetadata == null || paymentTerm == null || totalSegmentValue == null)
                throw new Exception("Related entity not found");

            var modeInfo = new ModeInfo
            {
                SegmentId = modeInfoDto.SegmentId,
                ContainerNumber = modeInfoDto.ContainerNumber,
                BookingNumber = modeInfoDto.BookingNumber,
                Mode = modeInfoDto.Mode,
                ServiceType = modeInfoDto.ServiceType,
                MasterBillOfLading = modeInfoDto.MasterBillOfLading,
                TotalLinearFeet = modeInfoDto.TotalLinearFeet,
                SteampShipLineId = modeInfoDto.SteampShipLineId,
                IntegrationMetadataId = modeInfoDto.IntegrationMetadataId,
                PaymentTermId = modeInfoDto.PaymentTermId,
                TotalSegmentValueId = modeInfoDto.TotalSegmentValueId
            };

            await _modeInfoRepository.AddAsync(modeInfo);

            return modeInfo.ModeInfoId;
        }

        public async Task UpdateModeInfoAsync(int modeInfoId, UpdateModeInfoDto modeInfoDto)
        {
            var modeInfo = await _modeInfoRepository.GetByIdAsync(modeInfoId) ??
                throw new Exception("ModeInfo not found");

            var steamShipLine = await _steamShipLineService.GetSteamShipLineByIdAsync(modeInfoDto.SteampShipLineId);
            var integrationMetadata = await _integrationMetadataService.GetIntegrationMetadataByIdAsync(modeInfoDto.IntegrationMetadataId);
            var paymentTerm = await _paymentTermService.GetPaymentTermByIdAsync(modeInfoDto.PaymentTermId);
            var totalSegmentValue = await _totalSegmentValueService.GetTotalSegmentValueByIdAsync(modeInfoDto.TotalSegmentValueId);

            if (steamShipLine == null || integrationMetadata == null || paymentTerm == null || totalSegmentValue == null)
                throw new Exception("Related entity not found");

            modeInfo.SegmentId = modeInfoDto.SegmentId;
            modeInfo.ContainerNumber = modeInfoDto.ContainerNumber;
            modeInfo.BookingNumber = modeInfoDto.BookingNumber;
            modeInfo.Mode = modeInfoDto.Mode;
            modeInfo.ServiceType = modeInfoDto.ServiceType;
            modeInfo.MasterBillOfLading = modeInfoDto.MasterBillOfLading;
            modeInfo.TotalLinearFeet = modeInfoDto.TotalLinearFeet;
            modeInfo.SteampShipLineId = modeInfoDto.SteampShipLineId;
            modeInfo.IntegrationMetadataId = modeInfoDto.IntegrationMetadataId;
            modeInfo.PaymentTermId = modeInfoDto.PaymentTermId;
            modeInfo.TotalSegmentValueId = modeInfoDto.TotalSegmentValueId;

            await _modeInfoRepository.UpdateAsync(modeInfo);
        }

        public async Task DeleteModeInfoAsync(int modeInfoId)
        {
            await _modeInfoRepository.DeleteAsync(modeInfoId);
        }
    }
}
