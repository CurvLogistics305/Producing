using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.DTOs.Responses;
using System.Linq.Expressions;

namespace ProducingAPI.Infrastructure.Extensions.Queryables
{
    public static class QueryableExtensions
    {
        // Enforce a sensible maximum so clients can’t request huge pages
        private const int MaxPageSize = 100;

        /// <summary>
        /// Applies count, sorting, paging, projection, and returns a PaginatedResult.
        /// </summary>
        public static async Task<PaginatedResult<TDto>> PaginateAsync<TEntity, TDto>(
            this IQueryable<TEntity> source,
            int pageNumber,
            int pageSize,
            string sortBy,
            string sortDirection,
            IDictionary<string, Expression<Func<TEntity, object>>> sortSelectors,
            Expression<Func<TEntity, TDto>> projection)
            where TEntity : class
        {
            // 0) Guard page inputs
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 1;
            pageSize = Math.Min(pageSize, MaxPageSize);

            // Use AsNoTrackingWithIdentityResolution for large queries with relations
            source = source.AsNoTrackingWithIdentityResolution();

            // 1) apply sorting (fall back to CreatedDate desc if missing)
            if (sortSelectors != null &&
                sortSelectors.TryGetValue(sortBy ?? string.Empty, out var sortExpr))
            {
                source = sortDirection.Equals("asc", StringComparison.OrdinalIgnoreCase)
                    ? source.OrderBy(sortExpr)
                    : source.OrderByDescending(sortExpr);
            }
            else if (sortSelectors != null &&
                     sortSelectors.TryGetValue("CreatedDate", out var defaultExpr))
            {
                source = source.OrderByDescending(defaultExpr);
            }

            // Apply split query for multiple collection navigations
            source = source.AsSplitQuery();

            //2) Get total count
            var totalCount = await source.CountAsync();

            // 3) paging + projection
            var items = await source
                .AsNoTracking()
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(projection)
                .ToListAsync();

            return new PaginatedResult<TDto>
            {
                Items = items,
                TotalCount = totalCount
            };
        }
    }
}
