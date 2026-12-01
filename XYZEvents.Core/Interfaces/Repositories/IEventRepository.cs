using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XYZEvents.Core.Entities;

namespace XYZEvents.Core.Repositories
{
    public interface IEventRepository : IGenericRepository<EEvent>
    {
        Task<IEnumerable<EEvent>> GetByCategoryAsync(int categoryId);
        Task<IEnumerable<EEvent>> GetByOrganizerAsync(int organizerId);
        Task<IEnumerable<EEvent>> GetPublishedAsync();
    }
}
