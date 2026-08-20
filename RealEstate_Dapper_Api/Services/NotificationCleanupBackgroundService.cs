using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RealEstate_Dapper_Api.Repositories.NotificationRepository;

namespace RealEstate_Dapper_Api.Services;

public sealed class NotificationCleanupBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IConfiguration _configuration;
    private readonly ILogger<NotificationCleanupBackgroundService> _logger;

    public NotificationCleanupBackgroundService(
        IServiceScopeFactory scopeFactory,
        IConfiguration configuration,
        ILogger<NotificationCleanupBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _configuration = configuration;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Bildirim temizlik arka plan servisi başlatıldı.");

        // Uygulama baslangicinda kisa bir bekleme
        try
        {
            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            return;
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            var readRetentionDays = _configuration.GetValue<int>("Notifications:ReadRetentionDays", 30);
            var unreadRetentionDays = _configuration.GetValue<int>("Notifications:UnreadRetentionDays", 60);
            var intervalHours = _configuration.GetValue<int>("Notifications:CleanupIntervalHours", 24);
            var batchSize = _configuration.GetValue<int>("Notifications:CleanupBatchSize", 500);

            try
            {
                using var scope = _scopeFactory.CreateScope();
                var repository = scope.ServiceProvider.GetRequiredService<INotificationRepository>();

                var deletedCount = await repository.CleanupExpiredNotificationsAsync(
                    readRetentionDays,
                    unreadRetentionDays,
                    batchSize,
                    stoppingToken
                );

                if (deletedCount > 0)
                {
                    _logger.LogInformation(
                        "Süresi dolan {DeletedCount} adet bildirim başarıyla temizlendi. (Okunmuş: >{ReadDays} gün, Okunmamış: >{UnreadDays} gün)",
                        deletedCount, readRetentionDays, unreadRetentionDays);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Bildirim temizliği sırasında hata oluştu.");
            }

            try
            {
                await Task.Delay(TimeSpan.FromHours(Math.Max(1, intervalHours)), stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }

        _logger.LogInformation("Bildirim temizlik arka plan servisi durduruldu.");
    }
}
