using UsersService.Core.Repositories;

namespace UsersService.Infrastructure.Persistence.Repositories;

public class RepositoryBase : IRepository
{
    protected readonly AppDbContext Context;

    public RepositoryBase(AppDbContext context)
    {
        Context = context;
    }

    public async ValueTask DisposeAsync()
    {
        await Context.DisposeAsync();
        GC.SuppressFinalize(this);
    }
}