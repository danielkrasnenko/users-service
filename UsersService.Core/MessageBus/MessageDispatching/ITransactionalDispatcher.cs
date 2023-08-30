namespace UsersService.Core.MessageBus.MessageDispatching;

public interface ITransactionalDispatcher : IMessageRequester
{
    Task EnqueueForPublishingAsync<T>(T message) where T : class;

    Task EnqueueForSendingAsync<T>(T message) where T : class;

    Task ReleaseAsync();
}