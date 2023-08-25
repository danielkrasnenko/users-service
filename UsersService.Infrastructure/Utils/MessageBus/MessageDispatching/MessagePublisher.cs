using MassTransit;
using UsersService.Core.MessageBus.MessageDispatching;

namespace UsersService.Infrastructure.Utils.MessageBus.MessageDispatching;

public class MessagePublisher : IMessagePublisher
{
    private readonly IPublishEndpoint _publishEndpoint;

    public MessagePublisher(IPublishEndpoint publishEndpoint)
    {
        _publishEndpoint = publishEndpoint;
    }

    public Task PublishAsync<T>(T message) where T : class
    {
        return _publishEndpoint.Publish(message);
    }
}