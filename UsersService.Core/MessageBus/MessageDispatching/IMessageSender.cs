namespace UsersService.Core.MessageBus.MessageDispatching;

public interface IMessageSender
{
    Task SendAsync<T>(T message) where T : class;
}