using StadiumAnalytics.Api.Services;
using StadiumAnalytics.Api.Models;
using StadiumAnalytics.Api.Events;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace StadiumAnalytics.Api.Services
{

    public class EventConsumerService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly GateActivityChannel _channel;

        public EventConsumerService(IServiceProvider serviceProvider, GateActivityChannel channel)
        {
            _serviceProvider = serviceProvider;
            _channel = channel;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await foreach (var @event in _channel.Reader.ReadAllAsync(stoppingToken))
            {

                using var scope = _serviceProvider.CreateScope();
                var repository = scope.ServiceProvider.GetRequiredService<IAnalyticsRepository>();

                var activity = new GateActivity
                {
                    Gate = @event.Gate,
                    Timestamp = @event.Timestamp,
                    NumberOfPeople = @event.NumberOfPeople,
                    Type = @event.Type
                };

                await repository.AddActivityAsync(activity);
            }
        }
    }
}