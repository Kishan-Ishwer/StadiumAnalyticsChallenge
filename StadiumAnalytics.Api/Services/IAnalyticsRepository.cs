using Microsoft.EntityFrameworkCore;
using StadiumAnalytics.Api.Data;
using StadiumAnalytics.Api.Models;


namespace StadiumAnalytics.Api.Services
{
    public interface IAnalyticsRepository
    {
        Task<List<AnalyticsSummaryDto>> GetGroupedSummaryAsync(
            string? gate,
            string? type,
            DateTime? startTime,
            DateTime? endTime,
            CancellationToken cancellationToken);

        Task AddActivityAsync(GateActivity activity);
    }
    public class AnalyticsRepository : IAnalyticsRepository
    {
        private readonly AnalyticsDbContext _context;

        public AnalyticsRepository(AnalyticsDbContext context) => _context = context;

        public async Task AddActivityAsync(GateActivity activity)
        {
            _context.GateActivities.Add(activity);
            await _context.SaveChangesAsync();
        }

        public async Task<List<AnalyticsSummaryDto>> GetGroupedSummaryAsync(
            string? gate, string? type, DateTime? startTime, DateTime? endTime, CancellationToken cancellationToken)
        {
            var query = _context.GateActivities.AsQueryable();

            if (!string.IsNullOrEmpty(gate))
                query = query.Where(a => a.Gate == gate);
            if (!string.IsNullOrEmpty(type))
                query = query.Where(a => a.Type == type);
            if (startTime.HasValue)
                query = query.Where(a => a.Timestamp >= startTime.Value);
            if (endTime.HasValue)
                query = query.Where(a => a.Timestamp <= endTime.Value);

            return await query
                .GroupBy(a => new { a.Gate, a.Type })
                .Select(g => new AnalyticsSummaryDto
                {
                    Gate = g.Key.Gate,
                    Type = g.Key.Type,
                    NumberOfPeople = g.Sum(a => (long)a.NumberOfPeople)
                })
                .ToListAsync(cancellationToken);
        }
    }
}