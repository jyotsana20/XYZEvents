using XYZEvents.Core.DTOs.Events;

namespace XYZEvents.Core.Interfaces.Services
{
    public interface IEventSummaryService
    {
        Task<EventSummaryDto> GetSummaryAsync(int eventId, string provider);
    }
}
