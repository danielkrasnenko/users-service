using Moq;
using SharedKernel.Services.UserAccessor;
using SharedKernel.Types;
using UsersService.Core.MessageBus.MessageDispatching;
using UsersService.Core.Repositories;

namespace UsersService.Core.UnitTests.Common.Base;

public abstract class TestsBase
{
    protected static readonly Guid DefaultUserId = Guid.Parse("00000000-0000-0000-0000-000000000001");

    protected const string DefaultUserEmail = "default-user@unit-tests.com";

    protected static readonly Mock<IUserAccessor> UserAccessor = new(MockBehavior.Strict);

    protected static readonly Mock<IUserAccessor> DefaultUserAccessor = CreateDefaultUserAccessor();

    protected static readonly Mock<IRepository> Repository = CreateRepository();

    protected static readonly Mock<IMessagePublisher> MessagePublisher = new(MockBehavior.Strict);

    protected static readonly Mock<IMessageRequester> MessageRequester = new(MockBehavior.Strict);

    protected static readonly Mock<IMessageSender> MessageSender = new(MockBehavior.Strict);

    private static Mock<IUserAccessor> CreateDefaultUserAccessor()
    {
        var userAccessor = new Mock<IUserAccessor>();

        userAccessor.Setup(a => a.UserId).Returns(DefaultUserId);
        userAccessor.Setup(a => a.Roles).Returns(new[] { AppUserRoleName.User });

        return userAccessor;
    }

    private static Mock<IRepository> CreateRepository()
    {
        var repository = new Mock<IRepository>();

        repository.Setup(r => r.BeginTransactionAsync()).Returns(Task.CompletedTask);
        repository.Setup(r => r.CommitTransactionAsync()).Returns(ValueTask.CompletedTask);
        repository.Setup(r => r.RollBackTransactionAsync()).Returns(ValueTask.CompletedTask);

        return repository;
    }
}