using AutoMapper;
using XYZEvents.Core.Constants;
using XYZEvents.Core.DTOs.Registertions;
using XYZEvents.Core.DTOs.Ticket;
using XYZEvents.Core.Entities;
using XYZEvents.Core.Exceptions;
using XYZEvents.Core.Interfaces.Services;
using XYZEvents.Core.Repositories;
using XYZEvents.Infrastructure.Data;
using iText.Kernel.Pdf;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace XYZEvents.Infrastructure.Services
{
    public class RegistrationService : IRegistrationService
    {
        private readonly IRegistrationRepository _registrationRepository;
        private readonly IEventRepository _eventRepository;
        private readonly ITicketService _ticketService;
        private readonly EventHubDbContext _dbContext;

        public RegistrationService(
            IRegistrationRepository registrationRepository,
            IEventRepository eventRepository,
            ITicketService ticketService,
            EventHubDbContext dbContext)
        {
            _registrationRepository = registrationRepository;
            _eventRepository = eventRepository;
            _ticketService = ticketService;
            _dbContext = dbContext;
        }

        public async Task<RegistrationReadDto> RegisterAsync(RegistrationCreateDto dto, int userId)
        {
            if (dto == null)
                throw new ValidationException("Registration data is required");

            await using var transaction = await _dbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            var ev = await _dbContext.Events.SingleOrDefaultAsync(e => e.Id == dto.EventId);
            if (ev == null)
                throw new NotFoundException("Event not found");

            await SyncEventStatusAsync(ev);
            if (!ev.IsPublished)
                throw new ValidationException("Cannot register for an unpublished event");

            if (ev.Status != "Upcoming")
                throw new ValidationException("Cannot register to an event that is not upcoming");

            var existing = await _dbContext.Registrations
                .Include(r => r.Ticket)
                .Include(r => r.Attendee)
                .SingleOrDefaultAsync(r => r.EventId == dto.EventId && r.AttendeeId == userId);

            if (existing != null && !existing.Status.Equals("Cancelled", StringComparison.OrdinalIgnoreCase))
                throw new ConflictException("User already registered for this event");

            if (ev.AvailableSeats <= 0)
                throw new ConflictException("No available seats left for this event");

            Registration registration;
            if (existing != null)
            {
                existing.Status = "Confirmed";
                existing.RegistrationDate = DateTime.UtcNow;
                existing.Event = ev;
                registration = existing;
            }
            else
            {
                registration = new Registration
                {
                    EventId = dto.EventId,
                    Event = ev,
                    AttendeeId = userId,
                    Attendee = await _dbContext.Users.SingleOrDefaultAsync(u => u.Id == userId)
                        ?? throw new NotFoundException("Participant not found"),
                    RegistrationDate = DateTime.UtcNow,
                    Status = "Confirmed"
                };
                await _dbContext.Registrations.AddAsync(registration);
            }

            ev.AvailableSeats--;
            await _dbContext.SaveChangesAsync();

            if (registration.Ticket == null)
            {
                await _ticketService.CreateAsync(new TicketCreateDto
                {
                    RegistrationId = registration.Id,
                    UserId = userId,
                    EventId = dto.EventId,
                    SeatNumber = $"S-{registration.Id}",
                    Price = ev.Price
                });
            }

            await transaction.CommitAsync();
            return MapToDto(registration, ev);
        }

        public async Task CancelRegistrationAsync(int registrationId, int currentUserId)
        {
            await using var transaction = await _dbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            var reg = await _dbContext.Registrations
                .Include(r => r.Event)
                .SingleOrDefaultAsync(r => r.Id == registrationId);
            if (reg == null)
                throw new NotFoundException("Registration not found");

            if (reg.AttendeeId != currentUserId)
                throw new ForbiddenException("You cannot cancel another user's registration");

            if (reg.Status.Equals("Cancelled", StringComparison.OrdinalIgnoreCase))
                throw new ConflictException("Registration is already cancelled");

            reg.Status = "Cancelled";
            reg.Event.AvailableSeats = Math.Min(reg.Event.Capacity, reg.Event.AvailableSeats + 1);
            await _dbContext.SaveChangesAsync();
            await transaction.CommitAsync();
        }

        public async Task<RegistrationReadDto?> GetByUserAndEventAsync(int userId, int eventId)
        {
            var reg = await _registrationRepository.GetByUserAndEventAsync(userId, eventId);
            if (reg == null) return null;

            var ev = await _eventRepository.GetByIdAsync(eventId);
            if (ev == null)
                return null;

            await SyncEventStatusAsync(ev);
            return MapToDto(reg, ev);
        }

        public async Task<IEnumerable<RegistrationReadDto>> GetByEventAsync(int eventId, int currentUserId, string role)
        {
            if (eventId <= 0)
                throw new ValidationException("Invalid event ID");

            var ev = await _eventRepository.GetByIdAsync(eventId);
            if (ev == null)
                throw new NotFoundException("Event not found");

            if (role != Permissions.SuperAdmin
                && (role != Permissions.EventOrganiser || ev.OrganizerId != currentUserId))
            {
                throw new ForbiddenException("You can only view registrations for your own events");
            }

            var registrations = await _registrationRepository.GetByEventAsync(eventId);
            await SyncEventStatusAsync(ev);

            return registrations.Select(r => MapToDto(r, ev));
        }

        public async Task<IEnumerable<RegistrationReadDto>> GetAllAsync()
        {
            var registrations = await _registrationRepository.GetAllWithDetailsAsync();
            return registrations.Select(r => new RegistrationReadDto
            {
                Id = r.Id,
                EventId = r.EventId,
                EventTitle = r.Event?.Title ?? "Unknown",
                AttendeeId = r.AttendeeId,
                AttendeeName = r.Attendee?.FullName ?? "Unknown",
                RegistrationDate = r.RegistrationDate,
                Status = r.Status,
                EventEndDate = r.Event?.EndDate ?? DateTime.MinValue,
                EventStatus = r.Event?.Status ?? "Unknown"
            });
        }

        public async Task<IEnumerable<RegistrationReadDto>> GetRegistrationsByUserAsync(int userId)
        {
            if (userId <= 0)
                throw new ValidationException("Invalid user ID");

            // GetByUserAsync
            var registrations = await _registrationRepository.GetByUserAsync(userId);
            foreach (var registration in registrations)
            {
                if (registration.Event != null)
                    await SyncEventStatusAsync(registration.Event);
            }

            return registrations.Select(r => new RegistrationReadDto
            {
                Id = r.Id,
                EventId = r.EventId,
                EventTitle = r.Event?.Title ?? "Unknown",
                AttendeeId = r.AttendeeId,
                AttendeeName = r.Attendee?.FullName ?? "Unknown",
                RegistrationDate = r.RegistrationDate,
                Status = r.Status,
                EventEndDate = r.Event?.EndDate ?? DateTime.MinValue,
                EventStatus = r.Event?.Status ?? "Unknown"
            });
        }

        // ====== Helper ======
        private static RegistrationReadDto MapToDto(Registration reg, EEvent ev)
        {
            return new RegistrationReadDto
            {
                Id = reg.Id,
                EventId = reg.EventId,
                EventTitle = ev.Title,
                AttendeeId = reg.AttendeeId,
                AttendeeName = reg.Attendee?.FullName ?? "Unknown",
                RegistrationDate = reg.RegistrationDate,
                Status = reg.Status,
                EventEndDate = ev.EndDate,
                EventStatus = ev.Status
            };
        }
        private async Task SyncEventStatusAsync(EEvent ev)
        {
            var previousStatus = ev.Status;
            SetStatusFromSchedule(ev);

            if (ev.Status != previousStatus)
            {
                await _eventRepository.UpdateAsync(ev);
            }
        }

        private static void SetStatusFromSchedule(EEvent ev)
        {
            if (ev.Status == "Cancelled")
                return;

            var now = DateTime.UtcNow;
            if (ev.EndDate <= now)
                ev.Status = "Inactive";
            else if (ev.StartDate <= now)
                ev.Status = "Active";
            else
                ev.Status = "Upcoming";
        }

    }
}
