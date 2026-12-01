using XYZEvents.Core.DTOs;
using XYZEvents.Core.DTOs.Registertions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XYZEvents.Core.Interfaces.Services
{
    public interface IRegistrationService
    {
        Task<RegistrationReadDto> RegisterAsync(RegistrationCreateDto dto, int userId);
        Task CancelRegistrationAsync(int registrationId, int currentUserId);
        Task<RegistrationReadDto?> GetByUserAndEventAsync(int userId, int eventId);
        Task<IEnumerable<RegistrationReadDto>> GetByEventAsync(int eventId, int currentUserId, string role);
        Task<IEnumerable<RegistrationReadDto>> GetAllAsync();
        Task<IEnumerable<RegistrationReadDto>> GetRegistrationsByUserAsync(int userId);
    }
}
