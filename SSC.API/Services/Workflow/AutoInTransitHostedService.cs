using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SSC.Domain.Enums;
using SSC.Persistence.Context;
using SSC.Persistence.Options;

namespace SSC.API.Services.Workflow
{
    public sealed class AutoInTransitHostedService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<AutoInTransitHostedService> _logger;
        private readonly WorkflowAutomationOptions _options;
        private bool _isRunning;

        public AutoInTransitHostedService(
            IServiceScopeFactory scopeFactory,
            IOptions<WorkflowAutomationOptions> options,
            ILogger<AutoInTransitHostedService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
            _options = options.Value;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            if (!_options.EnableAutoInTransit)
            {
                return;
            }

            var intervalMinutes = Math.Max(1, _options.AutoInTransitScanIntervalMinutes);
            using var timer = new PeriodicTimer(TimeSpan.FromMinutes(intervalMinutes));

            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                if (_isRunning)
                {
                    continue;
                }

                try
                {
                    _isRunning = true;
                    await PromoteAssignmentsAsync(stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Auto In-Transit workflow failed.");
                }
                finally
                {
                    _isRunning = false;
                }
            }
        }

        private async Task PromoteAssignmentsAsync(CancellationToken cancellationToken)
        {
            await using var scope = _scopeFactory.CreateAsyncScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var cutoff = DateTimeOffset.UtcNow.AddMinutes(-Math.Max(1, _options.AutoInTransitAfterMinutes));
            var batchSize = Math.Max(1, _options.BatchSize);

            var assignments = await context.BmuRiderAssignments
                .Include(assignment => assignment.Items)
                    .ThenInclude(item => item.SampleBarcode)
                .Include(assignment => assignment.Items)
                    .ThenInclude(item => item.SampleTicket)
                .Where(assignment => assignment.Status == BmuRiderAssignmentStatus.PickupCompleted &&
                                     assignment.PickupCompletedAt.HasValue &&
                                     assignment.PickupCompletedAt.Value <= cutoff &&
                                     !assignment.IsDeleted)
                .OrderBy(assignment => assignment.PickupCompletedAt)
                .Take(batchSize)
                .ToListAsync(cancellationToken);

            if (assignments.Count == 0)
            {
                return;
            }

            var now = DateTimeOffset.UtcNow;
            foreach (var assignment in assignments)
            {
                assignment.Status = BmuRiderAssignmentStatus.DepartedToLab;
                assignment.DepartedToLabAt ??= now;
                assignment.TargetDeliveryDeadline = assignment.TargetDeliveryMinutes.HasValue
                    ? now.AddMinutes(assignment.TargetDeliveryMinutes.Value)
                    : assignment.TargetDeliveryDeadline;

                foreach (var item in assignment.Items)
                {
                    item.Status = SampleStatus.InTransitToLab;
                    item.SampleBarcode.CurrentSampleStatus = SampleStatus.InTransitToLab;
                    item.SampleBarcode.BarcodeStatus = BarcodeStatus.InTransitToLab;
                    item.SampleTicket.Status = SampleStatus.InTransitToLab;
                }
            }

            await context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Auto In-Transit promoted {Count} assignments.", assignments.Count);
        }
    }
}
