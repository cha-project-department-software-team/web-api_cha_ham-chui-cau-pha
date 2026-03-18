using Backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services;

public class StationMonitorService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;

    public StationMonitorService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var stations = await db.StationStatus.ToListAsync();

            foreach (var station in stations)
            {
                var diff = DateTime.UtcNow - station.LastSeen;

                if (diff.TotalSeconds > 90)
                {
                    station.IsOnline = false;
                }
                else
                {
                    station.IsOnline = true;
                }
            }

            await db.SaveChangesAsync();

            await Task.Delay(30000, stoppingToken);
        }
    }
}