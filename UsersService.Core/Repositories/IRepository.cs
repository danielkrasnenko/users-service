namespace UsersService.Core.Repositories;

public interface IRepository : IAsyncDisposable
{
    Task BeginTransactionAsync();

    ValueTask CommitTransactionAsync();

    ValueTask RollBackTransactionAsync();
}