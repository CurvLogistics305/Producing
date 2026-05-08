using CSharpFunctionalExtensions;
using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.Address;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.ContactInfo;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.ContactInfo.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.Email;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.Phone;
using ProducingAPI.Core.Domain.DTOs.Entities.User;
using ProducingAPI.Core.Domain.DTOs.Responses;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Extensions.NestedObjectSelectors;
using ProducingAPI.Infrastructure.Extensions.Queryables;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.ContactInfo;
using System.Linq.Expressions;
using ContactInfoEntity = ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation.ContactInfo;

namespace ProducingAPI.Infrastructure.Repositories.Implementations.Entities.ContactInfo
{
    public class ContactInfoRepository(ApplicationDbContext context) : BaseRepository<ContactInfoEntity>(context), IContactInfoRepository
    {
        private static readonly Expression<Func<ContactInfoEntity, GetContactInfoDto>> ContactInfoProjection = c => new GetContactInfoDto
        {
            ContactInfoId = c.ContactInfoId,
            Name = c.Name,
            Title = c.Title,
            NickName = c.NickName,
            DateOfBirth = c.DateOfBirth,

            CreatedById = c.CreatedById,
            CreatedBy = c.CreatedBy == null ? null : new GetUserDto
            {
                UserId = c.CreatedById,
                FirstName = c.CreatedBy.FirstName,
                LastName = c.CreatedBy.LastName,
                Email = c.CreatedBy.Email,
                Title = c.CreatedBy.Title,
                AvatarUrl = c.CreatedBy.AvatarUrl
            },
            CreatedDate = c.CreatedDate,
            UpdatedById = c.UpdatedById,
            UpdatedBy = c.UpdatedBy == null ? null : new GetUserDto
            {
                UserId = c.UpdatedById,
                FirstName = c.UpdatedBy.FirstName,
                LastName = c.UpdatedBy.LastName,
                Email = c.UpdatedBy.Email,
                Title = c.UpdatedBy.Title,
                AvatarUrl = c.UpdatedBy.AvatarUrl
            },
            LastUpdatedOn = c.LastUpdatedOn,

            Addresses = c.Addresses
                .OrderByDescending(a => a.IsPrimary)
                .ThenBy(a => a.AddressId)
                .AsQueryable()
                .Select(NestedObjectSelectorExtensions.AddressSelector())
                .ToList(),
            Emails = c.Emails
                .OrderByDescending(e => e.IsPrimary)
                .ThenBy(e => e.EmailId)
                .AsQueryable()
                .Select(NestedObjectSelectorExtensions.EmailSelector())
                .ToList(),
            Phones = c.Phones
                .OrderByDescending(p => p.IsPrimary)
                .ThenBy(p => p.PhoneId)
                .AsQueryable()
                .Select(NestedObjectSelectorExtensions.PhoneSelector())
                .ToList(),

            AddressIds = c.Addresses.Select(a => a.AddressId).ToList(),
            EmailIds = c.Emails.Select(e => e.EmailId).ToList(),
            PhoneIds = c.Phones.Select(p => p.PhoneId).ToList()
        };

        public async Task<List<ContactInfoEntity>> SearchAsync(string query, int take = 5)
        {
            if (string.IsNullOrWhiteSpace(query))
                return [];

            var term = query.Trim();

            return await _context.ContactInfos
                .Include(c => c.Emails)
                .Include(c => c.Phones)
                .Where(c =>
                    (c.Name != null && c.Name.Contains(term)) ||
                    (c.NickName != null && c.NickName.Contains(term)) ||
                    (c.Title != null && c.Title.Contains(term)) ||

                    // Email search
                    c.Emails.Any(e => e.EmailAddress.Contains(term)) ||

                    // Phone search
                    c.Phones.Any(p => p.Number.Contains(term))
                )
                .OrderBy(c => c.Name)
                .Take(take)
                .ToListAsync();
        }

        public async Task<PaginatedResult<GetContactInfoDto>> GetContactInfosPaginatedAsync(ContactInfoQueryParameters parameters)
        {
            var query = _context.ContactInfos.AsQueryable();

            if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
            {
                var term = parameters.SearchTerm.Trim().ToLower();
                query = query.Where(c =>
                    (c.Name != null && c.Name.ToLower().Contains(term)) ||
                    (c.Title != null && c.Title.ToLower().Contains(term)) ||
                    (c.NickName != null && c.NickName.ToLower().Contains(term)) ||
                    c.Emails.Any(e => e.EmailAddress.ToLower().Contains(term)) ||
                    c.Phones.Any(p => p.Number.ToLower().Contains(term)));
            }

            if (!string.IsNullOrWhiteSpace(parameters.Name))
                query = query.Where(c => c.Name.Contains(parameters.Name));

            if (!string.IsNullOrWhiteSpace(parameters.Title))
                query = query.Where(c => c.Title.Contains(parameters.Title));

            if (!string.IsNullOrWhiteSpace(parameters.NickName))
                query = query.Where(c => c.NickName.Contains(parameters.NickName));

            if (parameters.DateOfBirthFrom.HasValue)
                query = query.Where(c => c.DateOfBirth >= parameters.DateOfBirthFrom.Value);

            if (parameters.DateOfBirthTo.HasValue)
            {
                var toDate = parameters.DateOfBirthTo.Value.Date.AddDays(1); // include the whole day
                query = query.Where(c => c.DateOfBirth < toDate);
            }

            var sortMap = new Dictionary<string, Expression<Func<ContactInfoEntity, object>>>(StringComparer.OrdinalIgnoreCase)
            {
                ["Name"] = c => c.Name,
                ["Title"] = c => c.Title,
                ["NickName"] = c => c.NickName,
                ["DateOfBirth"] = c => c.DateOfBirth,
                ["CreatedDate"] = c => c.CreatedDate,
                ["LastUpdatedOn"] = c => c.LastUpdatedOn
            };

            return await query.PaginateAsync(
                pageNumber: parameters.PageNumber,
                pageSize: parameters.PageSize,
                sortBy: parameters.SortBy,
                sortDirection: parameters.SortDirection,
                sortSelectors: sortMap,
                projection: ContactInfoProjection
            );
        }

        public async Task<GetContactInfoDto?> GetContactInfoDetailsByIdAsync(int contactInfoId)
        {
            return await _context.ContactInfos
                .AsNoTracking()
                .Where(c => c.ContactInfoId == contactInfoId)
                .Select(ContactInfoProjection)
                .FirstOrDefaultAsync();
        }
        // Additional methods specific to ContactInfo can be implemented here
    }
}
