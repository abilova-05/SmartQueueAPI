namespace SmartQueueAPI.DTOs
{
    public class QueueItemDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string Status { get; set; } = string.Empty;
        public int? Position { get; set; }
    }
}