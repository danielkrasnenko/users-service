using MassTransit;
using UsersService.Core.MessageBus.MessageDispatching;
using UsersService.Infrastructure.Persistence;

namespace UsersService.Infrastructure.Utils.MessageBus.MessageDispatching;

public class MessageSender : IMessageSender
{
    private readonly ISendEndpointProvider _sendEndpointProvider;

    private readonly AppDbContext _context;

    public MessageSender(ISendEndpointProvider sendEndpointProvider, AppDbContext context)
    {
        _sendEndpointProvider = sendEndpointProvider;
        _context = context;
    }

    public async Task PersistForSendingAsync<T>(T message) where T : class
    {
        await _sendEndpointProvider.Send(message);

        await _context.SaveChangesAsync();
    }
}