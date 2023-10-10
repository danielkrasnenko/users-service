using Moq;
using SharedKernel.Enums;
using UsersService.Core.Exceptions.Web;
using UsersService.Core.Helpers.UserHelper;
using UsersService.Core.Repositories;
using UsersService.Core.RequestHandlers.Users.v1.Commands.ChangePassword;
using UsersService.Core.UnitTests.Common.Base;

namespace UsersService.Core.UnitTests.RequestHandlers.Users.v1.Commands.ChangePassword;

public class ChangePasswordCommandHandlerTests : TestsBase, IDisposable
{
    private const string CurrentPassword = "hey123HEY#";

    private const string NewPassword = "pro123PRO#";

    private static readonly Mock<IUserRepository> UserRepository = new(MockBehavior.Strict);

    private static readonly Mock<IUserHelper> UserHelper = new(MockBehavior.Strict);

    public ChangePasswordCommandHandlerTests()
    {
        Setup();
    }

    public void Dispose()
    {
        Setup();
    }

    [Fact]
    public async Task Handle_ProvidedDataIdValid_ShouldSucceed()
    {
        var result = await CreateHandler().Handle(GenerateCommand(),
            CancellationToken.None);

        Assert.NotNull(result);
    }

    [Fact]
    public async Task Handle_UserIsNotActive_ShouldThrow()
    {
        UserHelper.Setup(h => h.CheckUserStatusAsync(AppUserStatus.Active)).ThrowsAsync(new ForbiddenException());

        await Assert.ThrowsAsync<ForbiddenException>(() => CreateHandler().Handle(GenerateCommand(),
            CancellationToken.None));
    }

    [Fact]
    public async Task Handle_CurrentPasswordIsWrong_ShouldThrow()
    {
        var command = GenerateCommand();

        UserRepository.Setup(r => r.CheckPasswordAsync(DefaultUserId, command.CurrentPassword)).ReturnsAsync(false);

        await Assert.ThrowsAsync<BadRequestException>(() => CreateHandler().Handle(command,
            CancellationToken.None));
    }

    [Fact]
    public async Task Handle_NewPasswordIsWrong_ShouldThrow()
    {
        var command = GenerateCommand();

        UserRepository.Setup(r => r.ChangePasswordAsync(DefaultUserId, command.CurrentPassword, command.NewPassword)).ReturnsAsync(false);

        await Assert.ThrowsAsync<BadRequestException>(() => CreateHandler().Handle(command,
            CancellationToken.None));
    }

    private ChangePasswordCommand GenerateCommand(string currentPassword = CurrentPassword,
        string confirmNewPassword = NewPassword, string newPassword = NewPassword) => new ChangePasswordCommand
    {
        CurrentPassword = currentPassword,
        ConfirmNewPassword = confirmNewPassword,
        NewPassword = newPassword
    };

    private ChangePasswordCommandHandler CreateHandler() =>
        new(UserRepository.Object, DefaultUserAccessor.Object, UserHelper.Object);

    private void Setup()
    {
        UserHelper.Setup(h => h.CheckUserStatusAsync(AppUserStatus.Active)).Returns(Task.CompletedTask);

        UserRepository.Setup(r => r.CheckPasswordAsync(DefaultUserId, CurrentPassword)).ReturnsAsync(true);

        UserRepository.Setup(r => r.ChangePasswordAsync(DefaultUserId, CurrentPassword, NewPassword)).ReturnsAsync(true);
    }
}