using MassTransit;
using UsersService.Core.MessageBus.MessageDispatching;
using UsersService.Infrastructure.Persistence;

namespace UsersService.Infrastructure.Utils.MessageBus.MessageDispatching;

public class MessagePublisher : IMessagePublisher
{
    private readonly IPublishEndpoint _publishEndpoint;

    private readonly AppDbContext _context;

    public MessagePublisher(IPublishEndpoint publishEndpoint, AppDbContext context)
    {
        _publishEndpoint = publishEndpoint;
        _context = context;
    }

    public async Task PersistForPublishingAsync<T>(T message) where T : class
    {
        await _publishEndpoint.Publish(message);

        await _context.SaveChangesAsync();
    }
}