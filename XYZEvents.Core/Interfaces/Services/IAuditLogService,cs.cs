using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XYZEvents.Core.DTOs;

namespace XYZEvents.Core.Interfaces.Services
{
    public interface IAuditLogService : IGenericService<AuditLogReadDto>
    {
        Task<IEnumerable<AuditLogReadDto>> GetByUserAsync(int userId);
        Task<IEnumerable<AuditLogReadDto>> GetByDateRangeAsync(DateTime start, DateTime end);
    }
}
