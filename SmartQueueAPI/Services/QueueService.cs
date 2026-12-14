using Microsoft.EntityFrameworkCore;
using SmartQueueAPI.Data;
using SmartQueueAPI.DTOs;
using SmartQueueAPI.Enums;
using SmartQueueAPI.Models;

namespace SmartQueueAPI.Services
{
    public class QueueService : IQueueService
    {
        private readonly AppDbContext _context;

        public QueueService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<QueueItemDto> CreateAsync(CreateQueueItemDto dto)
        {
            var item = new QueueItem
            {
                Name = dto.Name.Trim(),
                CreatedAt = DateTime.UtcNow,
                Status = QueueStatus.Waiting
            };

            _context.QueueItems.Add(item);
            await _context.SaveChangesAsync();

            return await MapToDtoAsync(item);
        }

        public async Task<List<QueueItemDto>> GetAllAsync()
        {
            // Use Id as a tie-breaker when creation times are equal.
            var items = await _context.QueueItems
                .AsNoTracking()
                .Where(x => x.Status == QueueStatus.Waiting)
                .OrderBy(x => x.CreatedAt)
                .ThenBy(x => x.Id)
                .ToListAsync();

            return items.Select((item, index) => new QueueItemDto
            {
                Id = item.Id,
                Name = item.Name,
                CreatedAt = item.CreatedAt,
                Status = item.Status.ToString(),
                Position = index + 1
            }).ToList();
        }

        public async Task<QueueItemDto?> GetByIdAsync(int id)
        {
            var item = await _context.QueueItems
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (item == null)
                return null;

            return await MapToDtoAsync(item);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var deletedCount = await _context.QueueItems
                .Where(x => x.Id == id)
                .ExecuteDeleteAsync();

            return deletedCount > 0;
        }

        public async Task<QueueItemDto?> CallNextAsync()
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            // Skip locked rows to prevent operators from calling the same customer.
            var items = await _context.QueueItems
                .FromSqlRaw("""
                    SELECT * FROM "QueueItems"
                    WHERE "Status" = 0
                    ORDER BY "CreatedAt", "Id"
                    LIMIT 1
                    FOR UPDATE SKIP LOCKED
                    """)
                .ToListAsync();

            var item = items.FirstOrDefault();

            if (item == null)
            {
                await transaction.CommitAsync();
                return null;
            }

            item.Status = QueueStatus.Serving;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return await MapToDtoAsync(item);
        }

        public async Task<bool> CompleteAsync(int id)
        {
            var updatedCount = await _context.QueueItems
                .Where(x => x.Id == id &&
                            x.Status == QueueStatus.Serving)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.Status, QueueStatus.Completed));

            return updatedCount > 0;
        }

        private async Task<QueueItemDto> MapToDtoAsync(QueueItem item)
        {
            int? position = null;

            // Only waiting customers have a queue position.
            if (item.Status == QueueStatus.Waiting)
            {
                position = await _context.QueueItems.CountAsync(x =>
                    x.Status == QueueStatus.Waiting &&
                    (x.CreatedAt < item.CreatedAt ||
                    (x.CreatedAt == item.CreatedAt && x.Id < item.Id))) + 1;
            }

            return new QueueItemDto
            {
                Id = item.Id,
                Name = item.Name,
                CreatedAt = item.CreatedAt,
                Status = item.Status.ToString(),
                Position = position
            };
        }
    }
}