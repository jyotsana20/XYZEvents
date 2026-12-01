using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XYZEvents.Core.Entities;

namespace XYZEvents.Core.Repositories
{
    public interface IPaymentRepository : IGenericRepository<Payment>
    {
        Task<IEnumerable<Payment>> GetByUserAsync(int userId);
        Task<IEnumerable<Payment>> GetByEventAsync(int eventId);
    }
}
