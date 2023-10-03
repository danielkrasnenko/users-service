using MassTransit;
using UsersService.Core.MessageBus.MessageDispatching;

namespace UsersService.Infrastructure.Utils.MessageBus.MessageDispatching;

public class MessageRequester : IMessageRequester
{
    private readonly IScopedClientFactory _clientFactory;

    public MessageRequester(IScopedClientFactory clientFactory)
    {
        _clientFactory = clientFactory;
    }

    public async Task<TResponse> RequestAsync<TRequest, TResponse>(TRequest message) where TRequest : class where TResponse : class
    {
        var client = _clientFactory.CreateRequestClient<TRequest>();

        var response = await client.GetResponse<TResponse>(message);
        return response.Message;
    }
}