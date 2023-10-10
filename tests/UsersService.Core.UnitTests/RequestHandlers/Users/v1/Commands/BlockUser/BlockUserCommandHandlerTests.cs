using Moq;
using SharedKernel.Enums;
using SharedKernel.Messages.User;
using SharedKernel.Services.AppClock;
using UsersService.Core.Exceptions.Web;
using UsersService.Core.Helpers.UserHelper;
using UsersService.Core.Repositories;
using UsersService.Core.RequestHandlers.Users.v1.Commands.BlockUser;
using UsersService.Core.UnitTests.Common.Base;

namespace UsersService.Core.UnitTests.RequestHandlers.Users.v1.Commands.BlockUser;

public class BlockUserCommandHandlerTests : TestsBase, IDisposable
{
    private static readonly Mock<IAppClock> AppClock = new(MockBehavior.Strict);

    private static readonly Mock<IUserBlockRepository> UserBlockRepository = new(MockBehavior.Strict);

    private static readonly Mock<IUserHelper> UserHelper = new(MockBehavior.Strict);

    private readonly Guid _userIdForBlocking = Guid.NewGuid();

    public BlockUserCommandHandlerTests()
    {
        UserHelper.Setup(h => h.CheckUserStatusAsync(AppUserStatus.Active)).Returns(Task.CompletedTask);
        UserBlockRepository.Setup(r => r.ExistsAsync(DefaultUserId, _userIdForBlocking)).ReturnsAsync(false);
    }

    public void Dispose()
    {
        UserHelper.Setup(h => h.CheckUserStatusAsync(AppUserStatus.Active)).Returns(Task.CompletedTask);
        UserBlockRepository.Setup(r => r.ExistsAsync(DefaultUserId, _userIdForBlocking)).ReturnsAsync(false);
    }

    [Fact]
    public void Handle_ProvidedDataIsValid_ShouldSucceed()
    {
        var timestamp = DateTime.UtcNow;

        AppClock.Setup(c => c.CurrentTimestamp).Returns(timestamp);

        UserBlockRepository.Setup(r => r.CreateAsync(DefaultUserId, _userIdForBlocking, timestamp));

        MessagePublisher.Setup(p => p.PersistForPublishingAsync(new UserBlockedMessage
        {
            InitiatorId = DefaultUserId,
            BlockedUserId = _userIdForBlocking
        })).Returns(Task.CompletedTask);

        var result = CreateHandler().Handle(new BlockUserCommand { UserIdForBlocking = _userIdForBlocking },
            CancellationToken.None);

        Assert.NotNull(result);
    }

    [Fact]
    public void Handle_ProvidedDataIsValidAndUserWasAlreadyBlocked_ShouldSucceed()
    {
        UserBlockRepository.Setup(r => r.ExistsAsync(DefaultUserId, _userIdForBlocking)).ReturnsAsync(true);

        var result = CreateHandler().Handle(new BlockUserCommand { UserIdForBlocking = _userIdForBlocking },
            CancellationToken.None);

        Assert.NotNull(result);
    }

    [Fact]
    public async Task Handle_UserIsNotActive_ShouldThrow()
    {
        UserHelper.Setup(h => h.CheckUserStatusAsync(AppUserStatus.Active)).ThrowsAsync(new ForbiddenException());

        await Assert.ThrowsAsync<ForbiddenException>(() => CreateHandler().Handle(
            new BlockUserCommand { UserIdForBlocking = DefaultUserId },
            CancellationToken.None));
    }

    [Fact]
    public async Task Handle_UserIsBlockingThemselves_ShouldThrow()
    {
       await Assert.ThrowsAsync<BadRequestException>(() => CreateHandler().Handle(
            new BlockUserCommand { UserIdForBlocking = DefaultUserId },
            CancellationToken.None));
    }

    private BlockUserCommandHandler CreateHandler() => new(Repository.Object, UserBlockRepository.Object,
        DefaultUserAccessor.Object, UserHelper.Object, AppClock.Object, MessagePublisher.Object);
}