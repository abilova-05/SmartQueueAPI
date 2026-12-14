using System.ComponentModel.DataAnnotations;

namespace SmartQueueAPI.DTOs
{
    public class CreateQueueItemDto
    {
        [Required]
        [StringLength(100, MinimumLength = 1)]
        public string Name { get; set; } = string.Empty;
    }
}