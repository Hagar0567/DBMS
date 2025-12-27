namespace dashProject.Models
{
    public class EmailFetcherBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _services;
        private readonly ILogger<EmailFetcherBackgroundService> _logger;
        private readonly IConfiguration _config;

        public EmailFetcherBackgroundService(
            IServiceProvider services,
            ILogger<EmailFetcherBackgroundService> logger,
            IConfiguration config)
        {
            _services = services;
            _logger = logger;
            _config = config;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Email Fetcher Background Service is starting...");

            // Get polling interval from config (default: 5 minutes)
            int pollingIntervalMinutes = _config.GetValue<int>("EmailFetcher:PollingIntervalMinutes", 5);
            var pollingInterval = TimeSpan.FromMinutes(pollingIntervalMinutes);

            _logger.LogInformation($"Email polling interval set to {pollingIntervalMinutes} minutes");

            // Wait 30 seconds after startup before first fetch
            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    _logger.LogInformation("Starting email fetch cycle...");

                    using var scope = _services.CreateScope();
                    var emailService = scope.ServiceProvider.GetRequiredService<EmailService>();

                    await emailService.FetchAllEmployeeEmailsAsync();

                    _logger.LogInformation($"Email fetch cycle completed. Next fetch in {pollingIntervalMinutes} minutes.");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error in email fetch cycle: {ex.Message}");
                }

                // Wait for next polling interval
                await Task.Delay(pollingInterval, stoppingToken);
            }

            _logger.LogInformation("Email Fetcher Background Service is stopping...");
        }
    }
}