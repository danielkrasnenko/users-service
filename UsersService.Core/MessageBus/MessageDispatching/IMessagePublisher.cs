namespace UsersService.Core.MessageBus.MessageDispatching;

public interface IMessagePublisher
{
    Task PublishAsync<T>(T message) where T : class;
}