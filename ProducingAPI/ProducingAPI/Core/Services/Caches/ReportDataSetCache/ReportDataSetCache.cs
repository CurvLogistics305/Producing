using Microsoft.Extensions.Caching.Memory;
using System.Data;

namespace ProducingAPI.Core.Services.Caches.ReportDataSetCache
{
    /// <summary>
    /// In-memory cache for temporary per-user report datasets.
    /// Used to avoid redundant DB queries when applying filters, joins, etc.
    /// </summary>
    public sealed class ReportDataSetCache : IReportDataSetCache
    {
        private readonly MemoryCache _cache;
        private readonly ILogger<ReportDataSetCache> _log;
        private readonly MemoryCacheEntryOptions _options;

        public ReportDataSetCache(ILogger<ReportDataSetCache> log)
        {
            _log = log;
            _cache = new MemoryCache(new MemoryCacheOptions
            {
                // Optional tweak: increase size limit if your reports can be large
                SizeLimit = 200
            });

            _options = new MemoryCacheEntryOptions
            {
                Size = 1,
                SlidingExpiration = TimeSpan.FromMinutes(15),
                AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1)
            };
        }

        private static string BuildKey(string userId, Guid datasetId)
            => $"ReportDataSet:{userId}:{datasetId}";

        public Guid Store(string userId, DataTable table)
        {
            var datasetId = Guid.NewGuid();
            var key = BuildKey(userId, datasetId);

            _cache.Set(key, table, _options);
            _log.LogDebug("Stored dataset {DatasetId} for user {UserId} with {RowCount} rows.",
                datasetId, userId, table.Rows.Count);

            return datasetId;
        }

        public bool TryGet(string userId, Guid datasetId, out DataTable? table)
        {
            var key = BuildKey(userId, datasetId);
            var found = _cache.TryGetValue(key, out var cached);

            table = cached as DataTable;

            _log.LogDebug(found
                ? "Cache hit for dataset {DatasetId} (User: {UserId})."
                : "Cache miss for dataset {DatasetId} (User: {UserId}).",
                datasetId, userId);

            return found;
        }

        public void Remove(string userId, Guid datasetId)
        {
            var key = BuildKey(userId, datasetId);
            _cache.Remove(key);
            _log.LogDebug("Removed dataset {DatasetId} for user {UserId}.", datasetId, userId);
        }

        public void RemoveAllForUser(string userId)
        {
            // IMemoryCache / MemoryCache don’t support enumeration.
            // We can maintain a per-user registry later if needed.
            _log.LogInformation("Requested cleanup for all datasets of user {UserId}. (No-op)", userId);
        }
    }
}
