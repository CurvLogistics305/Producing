using ProducingAPI.Core.Domain.Entities.Base;

namespace ProducingAPI.Infrastructure.Extensions.Helpers
{
    //NOTE: Review if to keep or remove entirely
    public static class AuditHelper
    {
        //NOTE: Review if Author is needed
        public static void ApplyAudit<T>(IEnumerable<T> entities) where T : BaseEntity
        {
            var now = DateTime.UtcNow;

            foreach (var entity in entities)
                entity.CreatedDate = now;
        }
    }
}
