using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.DTOs.Entities.User;
using ProducingAPI.Core.Domain.DTOs.Entities.User.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.Responses;
using ProducingAPI.Core.Domain.Entities.Global;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Extensions.Queryables;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities;
using System.Linq.Expressions;

namespace ProducingAPI.Infrastructure.Repositories.Implementations.Entities
{
    public class UserRepository(ApplicationDbContext context) : BaseRepository<User>(context), IUserRepository
    {
        public async Task<List<GetUserDto>> GetAllUsersAsync()
        {
            return await _context.Users
                .Select(u => new GetUserDto
                {
                    UserId = u.UserId,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Email = u.Email,
                    Title = u.Title,
                    AvatarUrl = u.AvatarUrl,
                    Roles = u.Roles,
                    IsActive = u.IsActive
                })
                .ToListAsync();
        }

        public async Task<PaginatedResult<GetUserDto>> GetSalesPeoplePaginatedAsync(SalesPeopleQueryParameters parameters)
        {
            // 1) Base query
            //var query = _context.Users.AsQueryable();

            //// 2) FILTER → ONLY SALES PEOPLE 
            //query = query.Where(u => u.Roles.Contains("SalesPerson"));
            var query = _context.Users
                .Where(u => u.Roles.Contains("SalesPerson"))
                .AsQueryable();

            // 3) SEARCH
            if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
            {
                var term = parameters.SearchTerm.Trim().ToLower();

                query = query.Where(u =>
                    u.FirstName.ToLower().Contains(term) ||
                    u.LastName.ToLower().Contains(term) ||
                    u.Email.ToLower().Contains(term)
                );
            }

            // 4) OPTIONAL FILTERS
            if (parameters.IsActive.HasValue)
                query = query.Where(u => u.IsActive == parameters.IsActive.Value);

            // 5) SORT MAP
            var sortMap = new Dictionary<string, Expression<Func<User, object>>>(StringComparer.OrdinalIgnoreCase)
            {
                ["FirstName"] = u => u.FirstName,
                ["Email"] = u => u.Email,
                ["IsActive"] = u => u.IsActive,
                ["CreatedAt"] = u => u.CreatedDate,
                ["CreatedDate"] = u => u.CreatedDate,
                ["CommissionRate"] = u => u.CommissionRate
            };

            // 6) PROJECTION
            Expression<Func<User, GetUserDto>> projection = u => new GetUserDto
            {
                UserId = u.UserId,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Email = u.Email,
                Title = u.Title,
                AvatarUrl = u.AvatarUrl,

                Roles = u.Roles,

                IsActive = u.IsActive,
                DeactivatedOn = u.DeactivatedOn,

                CreatedDate = u.CreatedDate,
                LastUpdatedOn = u.LastUpdatedOn,

                CreatedById = u.CreatedById,
                UpdatedById = u.UpdatedById,

                CommissionRate = u.CommissionRate
            };

            // 7) PAGINATION
            return await query.PaginateAsync(
                pageNumber: parameters.PageNumber,
                pageSize: parameters.PageSize,
                sortBy: parameters.SortBy,
                sortDirection: parameters.SortDirection,
                sortSelectors: sortMap,
                projection: projection
            );
        }

        public async Task<List<GetUserDto>> GetSalesPeopleAsync()
        {
            return await _context.Users
                .Where(u => u.Roles.Contains("SalesPerson"))
                .Select(u => new GetUserDto
                {
                    UserId = u.UserId,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Email = u.Email,
                    Title = u.Title,
                    AvatarUrl = u.AvatarUrl,
                    CommissionRate = u.CommissionRate,
                    IsActive = u.IsActive
                })
                .ToListAsync();
        }

        public async Task<List<GetUserDto>> GetAccountingEligibleUsersAsync()
        {
            return await _context.Users
                .Where(u => u.Roles.Contains("Accountant") || u.Roles.Contains("Admin"))
                .OrderBy(u => u.FirstName)
                .Select(u => new GetUserDto
                {
                    UserId = u.UserId,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Email = u.Email,
                    Title = u.Title,
                    AvatarUrl = u.AvatarUrl,
                    Roles = u.Roles,
                    IsActive = u.IsActive
                })
                .ToListAsync();
        }
    }
}
