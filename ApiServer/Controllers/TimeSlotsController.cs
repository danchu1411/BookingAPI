using BusinessObjects.Models;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace ApiServer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TimeSlotsController : ControllerBase
    {
        private readonly ITimeSlotService _timeSlotService;

        public TimeSlotsController(ITimeSlotService timeSlotService)
        {
            _timeSlotService = timeSlotService;
        }

        /// <summary>
        /// Get open time slots by date
        /// </summary>
        [HttpGet("open")]
        public async Task<ActionResult<List<DoctorTimeSlot>>> GetOpenTimeSlots([FromQuery] string date)
        {
            try
            {
                if (!DateOnly.TryParse(date, out var slotDate))
                    return BadRequest(new { message = "Invalid date format. Use YYYY-MM-DD" });

                var timeSlots = await _timeSlotService.GetOpenByDateAsync(slotDate);
                return Ok(timeSlots);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Get time slot by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<DoctorTimeSlot>> GetTimeSlot(long id)
        {
            try
            {
                var timeSlot = await _timeSlotService.GetByIdAsync(id);
                if (timeSlot == null)
                    return NotFound(new { message = "Time slot not found" });

                return Ok(timeSlot);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Create new time slot
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<DoctorTimeSlot>> CreateTimeSlot([FromBody] CreateTimeSlotRequest request)
        {
            try
            {
                var timeSlot = new DoctorTimeSlot
                {
                    DoctorId = request.DoctorId,
                    SlotDate = request.SlotDate,
                    StartTime = request.StartTime,
                    EndTime = request.EndTime,
                    Capacity = request.Capacity,
                    Status = request.Status ?? SlotStatus.Open
                };

                var createdTimeSlot = await _timeSlotService.CreateAsync(timeSlot);
                return CreatedAtAction(nameof(GetTimeSlot), new { id = createdTimeSlot.SlotId }, createdTimeSlot);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Update time slot status
        /// </summary>
        [HttpPatch("{id}/status")]
        public async Task<ActionResult> UpdateTimeSlotStatus(long id, [FromBody] UpdateStatusRequest request)
        {
            try
            {
                var success = await _timeSlotService.UpdateStatusAsync(id, request.Status);
                if (!success)
                    return NotFound(new { message = "Time slot not found" });

                return Ok(new { message = "Time slot status updated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Mark time slot as fulled if needed
        /// </summary>
        [HttpPost("{id}/mark-fulled")]
        public async Task<ActionResult> MarkTimeSlotFulled(long id)
        {
            try
            {
                await _timeSlotService.MarkFulledIfNeededAsync(id);
                return Ok(new { message = "Time slot capacity checked and updated if needed" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Delete time slot
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteTimeSlot(long id)
        {
            try
            {
                var success = await _timeSlotService.DeleteAsync(id);
                if (!success)
                    return NotFound(new { message = "Time slot not found or cannot be deleted" });

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }
    }

    public class CreateTimeSlotRequest
    {
        [Required]
        public int DoctorId { get; set; }

        [Required]
        public DateOnly SlotDate { get; set; }

        [Required]
        public TimeOnly StartTime { get; set; }

        [Required]
        public TimeOnly EndTime { get; set; }

        [Range(1, 10)]
        public byte Capacity { get; set; } = 1;

        public SlotStatus? Status { get; set; }
    }

    public class UpdateStatusRequest
    {
        [Required]
        public SlotStatus Status { get; set; }
    }
}
