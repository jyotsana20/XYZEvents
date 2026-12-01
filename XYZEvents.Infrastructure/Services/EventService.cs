using AutoMapper;
using XYZEvents.Core.Constants;
using XYZEvents.Core.DTOs;
using XYZEvents.Core.DTOs.Events;
using XYZEvents.Core.DTOs.Registertions;
using XYZEvents.Core.Entities;
using XYZEvents.Core.Exceptions;
using XYZEvents.Core.Interfaces.Services;
using XYZEvents.Core.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XYZEvents.Infrastructure.Services
{
    public class EventService : IEventService
    {
        private readonly IEventRepository _repository;
        private readonly IRegistrationService _registrationService;
        private readonly IMapper _mapper;

        public EventService(
            IEventRepository repository,
            IRegistrationService registrationService,
            IMapper mapper)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _registrationService = registrationService ?? throw new ArgumentNullException(nameof(registrationService));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public async Task<IEnumerable<EventReadDto>> GetAllAsync()
        {
            var events = await _repository.GetAllAsync();
            await SyncEventStatusesAsync(events);
            return _mapper.Map<IEnumerable<EventReadDto>>(events);
        }

        public async Task<IEnumerable<EventReadDto>> GetPublishedAsync()
        {
            var events = await _repository.GetPublishedAsync();
            await SyncEventStatusesAsync(events);
            return _mapper.Map<IEnumerable<EventReadDto>>(events);
        }

        public async Task<EventReadDto?> GetByIdAsync(int id)
        {
            if (id <= 0)
                throw new ValidationException("Invalid event ID");

            var ev = await _repository.GetByIdAsync(id);
            if (ev != null)
                await SyncEventStatusAsync(ev);

            return ev == null ? null : _mapper.Map<EventReadDto>(ev);
        }

        public async Task<EventReadDto?> GetVisibleByIdAsync(int id, int? currentUserId, string? role)
        {
            var ev = await GetByIdAsync(id);
            if (ev == null)
                return null;

            if (ev.IsPublished
                || role == Permissions.SuperAdmin
                || (role == Permissions.EventOrganiser && currentUserId == ev.OrganizerId))
            {
                return ev;
            }

            return null;
        }

        public async Task<EventReadDto> AddAsync(EventCreateDto dto, int currentUserId)
        {
            if (dto == null)
                throw new ValidationException("Event data is required");

            if (string.IsNullOrWhiteSpace(dto.Title))
                throw new ValidationException("Event title is required");

            if (dto.EndDate <= dto.StartDate)
                throw new ValidationException("End date must be after start date");

            if (dto.Capacity <= 0)
                throw new ValidationException("Capacity must be greater than zero");

            var ev = _mapper.Map<EEvent>(dto);
            ev.OrganizerId = currentUserId;
            ev.CreatedAt = DateTime.UtcNow;
            ev.AvailableSeats = dto.Capacity;
            ev.IsPublished = false;
            SetStatusFromSchedule(ev);

            await _repository.AddAsync(ev);
            return _mapper.Map<EventReadDto>(ev);
        }

        public async Task<EventReadDto> UpdateAsync(int id, EventUpdateDto dto, int currentUserId, string role)
        {
            if (id <= 0)
                throw new ValidationException("Invalid event ID");

            if (dto == null)
                throw new ValidationException("Event data is required");

            var existing = await _repository.GetByIdAsync(id);
            if (existing == null)
                throw new NotFoundException($"Event with ID {id} not found");

            EnsureCanManage(existing, currentUserId, role);

            if (dto.EndDate <= dto.StartDate)
                throw new ValidationException("End date must be after start date");

            if (dto.Capacity <= 0)
                throw new ValidationException("Capacity must be greater than zero");

            if (dto.Capacity != existing.Capacity)
            {
                var registeredCount = existing.Capacity - existing.AvailableSeats;
                if (dto.Capacity < registeredCount)
                    throw new ValidationException("New capacity cannot be less than the number of registered attendees");

                existing.AvailableSeats = dto.Capacity - registeredCount;
            }

            _mapper.Map(dto, existing);
            SetStatusFromSchedule(existing);
            await _repository.UpdateAsync(existing);

            return _mapper.Map<EventReadDto>(existing);
        }

        public async Task DeleteAsync(int id, int currentUserId, string role)
        {
            if (id <= 0)
                throw new ValidationException("Invalid event ID");

            var existing = await _repository.GetByIdAsync(id);
            if (existing == null)
                throw new NotFoundException($"Event with ID {id} not found");

            EnsureCanManage(existing, currentUserId, role);

            await _repository.DeleteAsync(id);
        }

        public async Task<IEnumerable<EventReadDto>> GetEventsByUserAsync(int userId)
        {
            if (userId <= 0)
                throw new ValidationException("Invalid user ID");

            var events = await _repository.GetByOrganizerAsync(userId);
            await SyncEventStatusesAsync(events);
            return _mapper.Map<IEnumerable<EventReadDto>>(events);
        }

        public async Task<EventReadDto> UpdateStatusAsync(int id, string status, int currentUserId, string role)
        {
            if (id <= 0)
                throw new ValidationException("Invalid event ID");

            var validStatuses = new[] { "Pending", "Upcoming", "Active", "Ongoing", "Completed", "Cancelled", "Inactive" };
            if (!validStatuses.Contains(status))
                throw new ValidationException($"Invalid status. Valid values: {string.Join(", ", validStatuses)}");

            var existing = await _repository.GetByIdAsync(id);
            if (existing == null)
                throw new NotFoundException($"Event with ID {id} not found");

            EnsureCanManage(existing, currentUserId, role);

            existing.Status = status;
            await _repository.UpdateAsync(existing);

            return _mapper.Map<EventReadDto>(existing);
        }

        public async Task<EventReadDto> PublishAsync(int id, int currentUserId, string role)
        {
            if (id <= 0)
                throw new ValidationException("Invalid event ID");

            var existing = await _repository.GetByIdAsync(id);
            if (existing == null)
                throw new NotFoundException($"Event with ID {id} not found");

            EnsureCanManage(existing, currentUserId, role);
            existing.IsPublished = true;
            await _repository.UpdateAsync(existing);

            return _mapper.Map<EventReadDto>(existing);
        }

        public async Task RegisterUserToEventAsync(int eventId, int userId)
        {
            await _registrationService.RegisterAsync(
                new RegistrationCreateDto { EventId = eventId },
                userId);
        }

        public async Task UnregisterUserFromEventAsync(int eventId, int userId)
        {
            var registration = await _registrationService.GetByUserAndEventAsync(userId, eventId);
            if (registration == null)
                throw new NotFoundException("Registration not found");

            await _registrationService.CancelRegistrationAsync(registration.Id, userId);
        }

        private async Task SyncEventStatusesAsync(IEnumerable<EEvent> events)
        {
            foreach (var ev in events)
            {
                await SyncEventStatusAsync(ev);
            }
        }

        private async Task SyncEventStatusAsync(EEvent ev)
        {
            var previousStatus = ev.Status;
            SetStatusFromSchedule(ev);

            if (ev.Status != previousStatus)
            {
                await _repository.UpdateAsync(ev);
            }
        }

        private static void SetStatusFromSchedule(EEvent ev)
        {
            if (ev.Status == "Cancelled")
                return;

            var now = DateTime.UtcNow;
            if (ev.EndDate <= now)
            {
                ev.Status = "Inactive";
            }
            else if (ev.StartDate <= now)
            {
                ev.Status = "Active";
            }
            else
            {
                ev.Status = "Upcoming";
            }
        }

        private static void EnsureCanManage(EEvent ev, int currentUserId, string role)
        {
            if (role == Permissions.SuperAdmin)
                return;

            if (role != Permissions.EventOrganiser || ev.OrganizerId != currentUserId)
                throw new ForbiddenException("You can only manage your own events");
        }
    }
}
