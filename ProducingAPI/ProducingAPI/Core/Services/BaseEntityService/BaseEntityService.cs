using ProducingAPI.Core.Domain.Entities.Base;

namespace ProducingAPI.Core.Services.BaseEntityService
{
    //NOTE: LEFT UNIMPLEMENTED. REVIEW
    public abstract class BaseEntityService<T> where T : BaseEntity
    {
        protected void SetCreatedAudit(T entity, string userId)
        {
            entity.CreatedById = userId;
            entity.CreatedDate = DateTime.UtcNow;
        }

        protected void SetUpdatedAudit(T entity, string userId)
        {
            entity.UpdatedById = userId;
            entity.LastUpdatedOn = DateTime.UtcNow;
        }
    }
}
