namespace UsersService.Core.MessageBus.MessageDispatching;

public interface IMessageRequester
{
    Task<TResponse> RequestAsync<TRequest, TResponse>(TRequest message) where TRequest : class where TResponse : class;
}