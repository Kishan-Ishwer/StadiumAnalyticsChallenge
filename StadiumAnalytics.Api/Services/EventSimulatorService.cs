using Microsoft.Extensions.Hosting;
using StadiumAnalytics.Api.Events;
using StadiumAnalytics.Api.Services;

namespace StadiumAnalytics.Api.Services
{
    public class EventSimulatorService : BackgroundService
    {
        private readonly GateActivityChannel _channel;
        private readonly ILogger<EventSimulatorService> _logger;
        private readonly Random _random = new();

        private static readonly string[] Gates = { "Gate A", "Gate B", "Gate C", "Gate D" };
        private static readonly string[] Types = { "enter", "leave" };

        public EventSimulatorService(
            GateActivityChannel channel,
            ILogger<EventSimulatorService> logger)
        {
            _channel = channel;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Event Simulator started.");

            // Loop indefinitely until the application is stopped
            while (!stoppingToken.IsCancellationRequested)
            {
                // Generate 1-5 events per cycle to simulate activity bursts
                for (int i = 0; i < _random.Next(1, 6); i++)
                {
                    var gate = Gates[_random.Next(Gates.Length)];
                    var type = Types[_random.Next(Types.Length)];

                    // Simulate 5 to 50 people entering/leaving in the last minute
                    var people = _random.Next(5, 51);

                    var newEvent = new GateActivityEvent(
                        Gate: gate,
                        Timestamp: DateTime.UtcNow,
                        NumberOfPeople: people,
                        Type: type
                    );

                    // Publish the event to the channel
                    await _channel.Writer.WriteAsync(newEvent, stoppingToken);
                    _logger.LogDebug("Published event: {Gate} {Type} {People}", gate, type, people);
                }

                // Wait 5 seconds before generating the next batch of events
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }
}