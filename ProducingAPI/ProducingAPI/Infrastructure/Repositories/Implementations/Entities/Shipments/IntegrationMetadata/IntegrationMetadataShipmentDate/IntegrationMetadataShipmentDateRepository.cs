using Microsoft.EntityFrameworkCore;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.IntegrationMetadata.IntegrationMetadataShipmentDate;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;
using IntegrationMetadataShipmentDateEntity = ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.IntegrationMetadataShipmentDate;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Shipments.IntegrationMetadata.IntegrationMetadataShipmentDate
{
    public class IntegrationMetadataShipmentDateRepository(ApplicationDbContext context) : BaseRepository<IntegrationMetadataShipmentDateEntity>(context), IIntegrationMetadataShipmentDateRepository
    {
        public async Task<List<int>> GetShipmentDateIdsByIntegrationMetadataId(int integrationMetadataId)
        {
            return await _context.IntegrationMetadataShipmentDates
                .Where(jt => jt.IntegrationMetadataId == integrationMetadataId)
                .Select(jt => jt.ShipmentDateId)
                .ToListAsync();
        }

        public async Task<List<int>> GetIntegrationMetadataIdsByShipmentDateId(int shipmentDateId)
        {
            return await _context.IntegrationMetadataShipmentDates
                .Where(jt => jt.ShipmentDateId == shipmentDateId)
                .Select(jt => jt.IntegrationMetadataId)
                .ToListAsync();
        }

        public async Task<IntegrationMetadataShipmentDateEntity> GetByIdsAsync(int integrationMetadataId, int shipmentDateId)
        {
            return await _context.IntegrationMetadataShipmentDates
                .FirstOrDefaultAsync(jt => jt.IntegrationMetadataId == integrationMetadataId && jt.ShipmentDateId == shipmentDateId);
        }

        public async Task DeleteAsync(int integrationMetadataId, int shipmentDateId)
        {
            var entry = await GetByIdsAsync(integrationMetadataId, shipmentDateId);

            if (entry != null)
            {
                _context.IntegrationMetadataShipmentDates.Remove(entry);
                await _context.SaveChangesAsync();
            }
        }
    }
}
