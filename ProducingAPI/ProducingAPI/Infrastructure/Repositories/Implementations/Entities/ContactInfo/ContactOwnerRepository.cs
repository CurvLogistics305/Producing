using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.ContactInfo;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Repositories.Implementations.Entities.ContactInfo
{
    public class ContactOwnerRepository(ApplicationDbContext context) : BaseRepository<ContactOwner>(context), IContactOwnerRepository
    {

        //public async Task<ContactOwner> GetContactOwnerByIdAsync(int contactOwnerId)
        //{
        //    return await _context.ContactOwners
        //        .Include(co => co.ContactInfo)  // Include the related ContactInfo entity
        //        .FirstOrDefaultAsync(co => co.ContactOwnerId == contactOwnerId);
        //}
        public Task<ContactOwner> GetContactOwnerByIdAsync(int contactOwnerId)
        {
            throw new NotImplementedException();
        }
    }
}
