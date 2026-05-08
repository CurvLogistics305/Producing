using System.Data;

namespace ProducingAPI.Core.Services.Caches.ReportDataSetCache
{
    public interface IReportDataSetCache
    {
        /// <summary>
        /// Stores a DataTable for a specific user and returns its generated datasetId.
        /// </summary>
        Guid Store(string userId, DataTable table);

        /// <summary>
        /// Attempts to retrieve a cached dataset for a user by ID.
        /// </summary>
        bool TryGet(string userId, Guid datasetId, out DataTable? table);

        /// <summary>
        /// Removes a specific dataset for a user (optional cleanup).
        /// </summary>
        void Remove(string userId, Guid datasetId);

        /// <summary>
        /// Removes all datasets belonging to a given user (e.g. logout or session timeout).
        /// </summary>
        void RemoveAllForUser(string userId);
    }
}
