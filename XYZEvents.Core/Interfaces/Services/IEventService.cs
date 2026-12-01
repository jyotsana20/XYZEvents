using XYZEvents.Core.DTOs.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace XYZEvents.Core.Interfaces.Services
{
    public interface IEventService
    {
        Task<IEnumerable<EventReadDto>> GetAllAsync();
        Task<IEnumerable<EventReadDto>> GetPublishedAsync();
        Task<EventReadDto?> GetByIdAsync(int id);
        Task<EventReadDto?> GetVisibleByIdAsync(int id, int? currentUserId, string? role);
        Task<EventReadDto> AddAsync(EventCreateDto dto, int userId);
        Task<EventReadDto> UpdateAsync(int id, EventUpdateDto dto, int userId, string role);
        Task DeleteAsync(int id, int userId, string role);
        Task<EventReadDto> UpdateStatusAsync(int id, string status, int userId, string role);
        Task<EventReadDto> PublishAsync(int id, int userId, string role);
        Task<IEnumerable<EventReadDto>> GetEventsByUserAsync(int userId);
        Task RegisterUserToEventAsync(int eventId, int userId);
        Task UnregisterUserFromEventAsync(int eventId, int userId);


    }
}
