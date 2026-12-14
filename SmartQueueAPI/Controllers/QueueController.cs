using Microsoft.AspNetCore.Mvc;
using SmartQueueAPI.DTOs;
using SmartQueueAPI.Services;

namespace SmartQueueAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class QueueController : ControllerBase
    {
        private readonly IQueueService _queueService;

        public QueueController(IQueueService queueService)
        {
            _queueService = queueService;
        }

        [HttpPost]
        [ProducesResponseType(typeof(QueueItemDto), 201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Create(CreateQueueItemDto dto)
        {
            var item = await _queueService.CreateAsync(dto);

            return CreatedAtAction(nameof(GetById),
                new { id = item.Id }, item);
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<QueueItemDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var items = await _queueService.GetAllAsync();

            return Ok(items);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(QueueItemDto), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _queueService.GetByIdAsync(id);

            if (item == null)
                return NotFound(new { message = "Customer not found." });

            return Ok(item);
        }

        [HttpPost("next")]
        [ProducesResponseType(typeof(QueueItemDto), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> CallNext()
        {
            var item = await _queueService.CallNextAsync();

            if (item == null)
                return NotFound(new { message = "No waiting customers." });

            return Ok(item);
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _queueService.DeleteAsync(id);

            if (!deleted)
                return NotFound(new { message = "Customer not found." });

            return NoContent();
        }

        [HttpPatch("{id:int}/complete")]
        [ProducesResponseType(204)]
        [ProducesResponseType(409)]
        public async Task<IActionResult> Complete(int id)
        {
            var completed = await _queueService.CompleteAsync(id);

            if (!completed)
                return Conflict(new
                {
                    message = "Customer not found or not being served."
                });

            return NoContent();
        }
    }
}