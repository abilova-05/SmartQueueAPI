using SmartQueueAPI.Enums;

namespace SmartQueueAPI.Models
{
    public class QueueItem
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public QueueStatus Status { get; set; } = QueueStatus.Waiting;
    }
}