using System.Threading.Channels;
using StadiumAnalytics.Api.Events;

namespace StadiumAnalytics.Api.Services
{

    public class GateActivityChannel
    {
        private readonly Channel<GateActivityEvent> _channel = Channel.CreateUnbounded<GateActivityEvent>();

        public ChannelReader<GateActivityEvent> Reader => _channel.Reader;
        public ChannelWriter<GateActivityEvent> Writer => _channel.Writer;
    }
}