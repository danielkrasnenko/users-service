namespace UsersService.Core.MessageBus.MessageDispatching;

public interface IMessagePublisher
{
    Task PersistForPublishingAsync<T>(T message) where T : class;
}