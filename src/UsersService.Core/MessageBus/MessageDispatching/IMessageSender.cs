namespace UsersService.Core.MessageBus.MessageDispatching;

public interface IMessageSender
{
    Task PersistForSendingAsync<T>(T message) where T : class;
}