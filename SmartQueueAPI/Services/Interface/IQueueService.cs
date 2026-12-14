using SmartQueueAPI.DTOs;

namespace SmartQueueAPI.Services
{
    public interface IQueueService
    {
        Task<QueueItemDto> CreateAsync(CreateQueueItemDto dto);

        Task<List<QueueItemDto>> GetAllAsync();

        Task<QueueItemDto?> GetByIdAsync(int id);

        Task<QueueItemDto?> CallNextAsync();

        Task<bool> DeleteAsync(int id);
        Task<bool> CompleteAsync(int id);
    }
}