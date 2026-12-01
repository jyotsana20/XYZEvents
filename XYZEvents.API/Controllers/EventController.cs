using XYZEvents.Core.Constants;
using XYZEvents.Core.DTOs;
using XYZEvents.Core.DTOs.Events;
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
    public class EventController : ControllerBase
    {
        private readonly IEventService _service;
        private readonly IEventSummaryService _summaryService;

        public EventController(IEventService service, IEventSummaryService summaryService)
        {
            _service = service;
            _summaryService = summaryService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EventReadDto>>> GetAll()
        {
            return Ok(User.IsInRole(Permissions.SuperAdmin)
                ? await _service.GetAllAsync()
                : await _service.GetPublishedAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EventReadDto>> GetById(int id)
        {
            var userId = User.Identity?.IsAuthenticated == true
                && int.TryParse(User.FindFirst("id")?.Value, out var parsedUserId)
                    ? parsedUserId
                    : (int?)null;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            var ev = await _service.GetVisibleByIdAsync(id, userId, role);
            if (ev == null)
                return NotFound(new { message = "Event not found" });
            return Ok(ev);
        }

        [Authorize(Roles = $"{Permissions.SuperAdmin},{Permissions.EventOrganiser},{Permissions.Participant}")]
        [HttpGet("{id}/summary")]
        public async Task<ActionResult<EventSummaryDto>> GetSummary(int id, [FromQuery] string provider = "openai")
        {
            var userId = int.Parse(User.FindFirst("id")!.Value);
            var role = User.FindFirst(ClaimTypes.Role)!.Value;
            if (await _service.GetVisibleByIdAsync(id, userId, role) == null)
                return NotFound(new { message = "Event not found" });

            var summary = await _summaryService.GetSummaryAsync(id, provider);
            return Ok(summary);
        }


        [HttpPost]
        [Authorize(Roles = $"{Permissions.SuperAdmin},{Permissions.EventOrganiser}")]
        public async Task<ActionResult<EventReadDto>> Create([FromBody] EventCreateDto dto)
        {
            var userId = int.Parse(User.FindFirst("id")!.Value);
            var created = await _service.AddAsync(dto, userId);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = $"{Permissions.SuperAdmin},{Permissions.EventOrganiser}")]
        public async Task<ActionResult<EventReadDto>> Update(int id, [FromBody] EventUpdateDto dto)
        {
            var userId = int.Parse(User.FindFirst("id")!.Value);
            var role = User.FindFirst(ClaimTypes.Role)!.Value;
            var updated = await _service.UpdateAsync(id, dto, userId, role);
            return Ok(updated);
        }


        [HttpDelete("{id}")]
        [Authorize(Roles = $"{Permissions.SuperAdmin},{Permissions.EventOrganiser}")]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = int.Parse(User.FindFirst("id")!.Value);
            var role = User.FindFirst(ClaimTypes.Role)!.Value;
            await _service.DeleteAsync(id, userId, role);
            return NoContent();
        }

        [Authorize(Roles = $"{Permissions.SuperAdmin},{Permissions.EventOrganiser}")]
        [HttpGet("my-events")]
        public async Task<ActionResult<IEnumerable<EventReadDto>>> GetMyEvents()
        {
            var userId = int.Parse(User.FindFirst("id")!.Value);
            return Ok(await _service.GetEventsByUserAsync(userId));
        }


        [HttpPatch("{id}/status")]
        [Authorize(Roles = $"{Permissions.SuperAdmin},{Permissions.EventOrganiser}")]
        public async Task<ActionResult<EventReadDto>> UpdateStatus(int id, [FromBody] string status)
        {
            var userId = int.Parse(User.FindFirst("id")!.Value);
            var role = User.FindFirst(ClaimTypes.Role)!.Value;
            var updated = await _service.UpdateStatusAsync(id, status, userId, role);
            return Ok(updated);
        }

        [HttpPost("{id}/publish")]
        [Authorize(Roles = $"{Permissions.SuperAdmin},{Permissions.EventOrganiser}")]
        public async Task<ActionResult<EventReadDto>> Publish(int id)
        {
            var userId = int.Parse(User.FindFirst("id")!.Value);
            var role = User.FindFirst(ClaimTypes.Role)!.Value;
            var published = await _service.PublishAsync(id, userId, role);
            return Ok(published);
        }
    }
}
