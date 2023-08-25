using MassTransit;
using UsersService.Core.MessageBus.MessageDispatching;

namespace UsersService.Infrastructure.Utils.MessageBus.MessageDispatching;

public class MessageSender : IMessageSender
{
    private readonly ISendEndpointProvider _sendEndpointProvider;

    public MessageSender(ISendEndpointProvider sendEndpointProvider)
    {
        _sendEndpointProvider = sendEndpointProvider;
    }

    public Task SendAsync<T>(T message) where T : class
    {
        return _sendEndpointProvider.Send(message);
    }
}