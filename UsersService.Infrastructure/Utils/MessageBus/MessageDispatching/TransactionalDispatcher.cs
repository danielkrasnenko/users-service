using MassTransit;
using MassTransit.Transactions;
using UsersService.Core.MessageBus.MessageDispatching;

namespace UsersService.Infrastructure.Utils.MessageBus.MessageDispatching;

public class TransactionalDispatcher : ITransactionalDispatcher
{
    private readonly ITransactionalBus _transactionalBus;

    public TransactionalDispatcher(ITransactionalBus transactionalBus)
    {
        _transactionalBus = transactionalBus;
    }

    public async Task<TResponse> RequestAsync<TRequest, TResponse>(TRequest message) where TRequest : class where TResponse : class
    {
        var responseTask= _transactionalBus.Request<TRequest, TResponse>(message);

        await _transactionalBus.Release();

        var response = await responseTask;

        return response.Message;
    }

    public Task EnqueueForPublishingAsync<T>(T message) where T : class
    {
        return _transactionalBus.Publish(message);
    }

    public Task EnqueueForSendingAsync<T>(T message) where T : class
    {
        return _transactionalBus.Send(message);
    }

    public Task ReleaseAsync()
    {
        return _transactionalBus.Release();
    }
}