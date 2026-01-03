using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventPlanner.Audit
{
    public interface IAuditRepository
    {
        Task LogCreateAsync<T>(string entity, int entityId, T newValues);
        Task LogReadAsync<T>(string entity, int entityId, T values);
        Task LogUpdateAsync<T>(string entity, int entityId, T oldValues, T newValues);
        Task LogDeleteAsync<T>(string entity, int entityId, T oldValues);
        Task<List<AuditLog>> GetAuditResultsAsync(string? operation, string? entity);
    }
}
