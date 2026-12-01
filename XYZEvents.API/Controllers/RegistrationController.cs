using XYZEvents.Core.Constants;
using XYZEvents.Core.DTOs.Registertions;
using XYZEvents.Core.DTOs.Ticket;
using XYZEvents.Core.Entities;
using XYZEvents.Core.Exceptions;
using XYZEvents.Core.Interfaces.Services;
using XYZEvents.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace XYZEvents.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RegistrationController : ControllerBase
    {
        private readonly IRegistrationService _registrationService;

        public RegistrationController(IRegistrationService registrationService)
        {
            _registrationService = registrationService;
        }

        [Authorize(Roles = $"{Permissions.SuperAdmin}")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RegistrationReadDto>>> GetAll()
        {
            return Ok(await _registrationService.GetAllAsync());
        }

        [Authorize(Roles = $"{Permissions.Participant}")]
        [HttpPost]
        public async Task<ActionResult<RegistrationReadDto>> Register([FromBody] RegistrationCreateDto dto)
        {
            var userId = int.Parse(User.FindFirst("id")!.Value);
            var registration = await _registrationService.RegisterAsync(dto, userId);
            return Ok(registration);
        }

        [Authorize(Roles = $"{Permissions.Participant}")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Cancel(int id)
        {
            var userId = int.Parse(User.FindFirst("id")!.Value);
            await _registrationService.CancelRegistrationAsync(id, userId);
            return NoContent();
        }

        [Authorize(Roles = $"{Permissions.Participant}")]
        [HttpGet("my-registrations")]
        public async Task<ActionResult<IEnumerable<RegistrationReadDto>>> GetMyRegistrations()
        {
            var userId = int.Parse(User.FindFirst("id")!.Value);
            return Ok(await _registrationService.GetRegistrationsByUserAsync(userId));
        }

        [Authorize(Roles = $"{Permissions.SuperAdmin},{Permissions.EventOrganiser}")]
        [HttpGet("event/{eventId}")]
        public async Task<ActionResult<IEnumerable<RegistrationReadDto>>> GetByEvent(int eventId)
        {
            var userId = int.Parse(User.FindFirst("id")!.Value);
            var role = User.FindFirst(ClaimTypes.Role)!.Value;
            return Ok(await _registrationService.GetByEventAsync(eventId, userId, role));
        }

        [Authorize(Roles = $"{Permissions.Participant}")]
        [HttpGet("user/{userId}/event/{eventId}")]
        public async Task<ActionResult<RegistrationReadDto>> GetByUserAndEvent(int userId, int eventId)
        {
            var currentUserId = int.Parse(User.FindFirst("id")!.Value);
            if (userId != currentUserId)
                throw new ForbiddenException("You can only view your own bookings");

            var result = await _registrationService.GetByUserAndEventAsync(userId, eventId);
            if (result == null)
                return NotFound(new { message = "Registration not found" });
            return Ok(result);
        }
    }
}
