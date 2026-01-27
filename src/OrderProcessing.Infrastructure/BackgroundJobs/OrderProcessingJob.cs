using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OrderProcessing.Domain.Interfaces;

namespace OrderProcessing.Infrastructure.BackgroundJobs;

public class OrderProcessingJob : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<OrderProcessingJob> _logger;
    private readonly TimeSpan _interval = TimeSpan.FromMinutes(5);

    public OrderProcessingJob(IServiceScopeFactory scopeFactory, ILogger<OrderProcessingJob> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(_interval);

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var orderService = scope.ServiceProvider.GetRequiredService<IOrderService>();
                await orderService.ProcessPendingOrdersAsync();
                _logger.LogInformation("Background job: processed pending orders.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Background job: error processing pending orders.");
            }
        }
    }
}
