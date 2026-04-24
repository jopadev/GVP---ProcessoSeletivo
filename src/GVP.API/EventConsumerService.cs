namespace GVP.API
{
    public class EventConsumerService : BackgroundService
    {
        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // Consumo contínuo de mensagens
            return Task.CompletedTask;
        }
    }
}
