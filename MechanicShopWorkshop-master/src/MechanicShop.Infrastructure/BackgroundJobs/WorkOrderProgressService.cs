using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Domain.Workorders.Enums;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace MechanicShop.Infrastructure.BackgroundJobs;

/// <summary>
/// Automatically transitions Work Orders based on time:
///   • Scheduled  → InProgress  when StartAtUtc ≤ now
///   • InProgress → Completed   when EndAtUtc   ≤ now
/// Cancelled orders are never touched.
/// Runs every 60 seconds.
/// </summary>
public class WorkOrderProgressService(
    IServiceScopeFactory scopeFactory,
    ILogger<WorkOrderProgressService> logger,
    TimeProvider dateTime) : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory = scopeFactory;
    private readonly ILogger<WorkOrderProgressService> _logger = logger;
    private readonly TimeProvider _dateTime = dateTime;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(60));

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<IAppDbContext>();
                var cache = scope.ServiceProvider.GetRequiredService<HybridCache>();

                var now = _dateTime.GetUtcNow();
                bool anyChanges = false;

                // ── 1. Scheduled → InProgress (start time reached) ──
                var toStart = await db.WorkOrders
                    .Where(w => w.State == WorkOrderState.Scheduled && w.StartAtUtc <= now)
                    .ToListAsync(stoppingToken);

                if (toStart.Count > 0)
                {
                    foreach (var wo in toStart)
                    {
                        var result = wo.UpdateState(WorkOrderState.InProgress);
                        if (result.IsError)
                        {
                            _logger.LogWarning(
                                "Could not transition WorkOrder {Id} to InProgress: {Error}",
                                wo.Id,
                                result.Errors);
                        }
                    }

                    anyChanges = true;

                    _logger.LogInformation(
                        "Transitioned {Count} work orders to InProgress: {Ids}",
                        toStart.Count,
                        toStart.Select(w => w.Id));
                }

                // ── 2. InProgress → Completed (end time passed) ──
                var toComplete = await db.WorkOrders
                    .Where(w => w.State == WorkOrderState.InProgress && w.EndAtUtc <= now)
                    .ToListAsync(stoppingToken);

                if (toComplete.Count > 0)
                {
                    foreach (var wo in toComplete)
                    {
                        var result = wo.UpdateState(WorkOrderState.Completed);
                        if (result.IsError)
                        {
                            _logger.LogWarning(
                                "Could not transition WorkOrder {Id} to Completed: {Error}",
                                wo.Id,
                                result.Errors);
                        }
                    }

                    anyChanges = true;

                    _logger.LogInformation(
                        "Transitioned {Count} work orders to Completed: {Ids}",
                        toComplete.Count,
                        toComplete.Select(w => w.Id));
                }

                // ── Save & invalidate cache once if anything changed ──
                if (anyChanges)
                {
                    await db.SaveChangesAsync(stoppingToken);
                    await cache.RemoveByTagAsync("work-order", stoppingToken);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in WorkOrderProgressService.");
            }
        }
    }
}
