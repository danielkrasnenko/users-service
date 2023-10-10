using Moq;
using SharedKernel.Enums;
using SharedKernel.Messages.User;
using UsersService.Core.Exceptions.Web;
using UsersService.Core.Helpers.CodeConfirmationHelper;
using UsersService.Core.Helpers.UserHelper;
using UsersService.Core.Repositories;
using UsersService.Core.RequestHandlers.Users.v1.Commands.ChangeEmail;
using UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;
using UsersService.Core.UnitTests.Common.Base;

namespace UsersService.Core.UnitTests.RequestHandlers.Users.v1.Commands.ChangeEmail;

public class ChangeEmailCommandHandlerTests : TestsBase, IDisposable
{
    private const string NewEmail = "new@gmail.com";

    private const string ValidCode = "666666";

    private static readonly Mock<IUserRepository> UserRepository = new(MockBehavior.Strict);

    private static readonly Mock<IEmailConfirmationRepository> EmailConfirmationRepository = new(MockBehavior.Strict);

    private static readonly Mock<IUserHelper> UserHelper = new(MockBehavior.Strict);

    private static readonly Mock<ICodeConfirmationHelper> CodeConfirmationHelper = new(MockBehavior.Strict);

    private string _emptyErrorMessage = string.Empty;

    private readonly EmailConfirmationDto _emailConfirmation = new()
    {
        Email = NewEmail,
        EmailValid = true,
        Code = ValidCode,
        CodeSentCount = 1,
        CodeGeneratedAt = DateTime.MaxValue,
        CodeLastSentAt = DateTime.MaxValue
    };

    public ChangeEmailCommandHandlerTests()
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
        var result = await CreateHandler().Handle(new ChangeEmailCommand
            { NewEmail = _emailConfirmation.Email, ConfirmationCode = _emailConfirmation.Code }, CancellationToken.None);

        Assert.NotNull(result);
    }
    
    [Fact]
    public async Task Handle_UserIsNotActive_ShouldThrow()
    {
        UserHelper.Setup(h => h.CheckUserStatusAsync(AppUserStatus.Active)).ThrowsAsync(new ForbiddenException());

        await Assert.ThrowsAsync<ForbiddenException>(() => CreateHandler().Handle(new ChangeEmailCommand
                { NewEmail = _emailConfirmation.Email, ConfirmationCode = _emailConfirmation.Code },
            CancellationToken.None));
    }

    [Fact]
    public async Task Handle_CodeConfirmationIsInvalid_ShouldThrow()
    {
        CodeConfirmationHelper
            .Setup(h => h.ValidateCodeConfirmation(_emailConfirmation, _emailConfirmation.Code, out _emptyErrorMessage))
            .Returns(false);

        await Assert.ThrowsAsync<BadRequestException>(() => CreateHandler().Handle(new ChangeEmailCommand
                { NewEmail = _emailConfirmation.Email, ConfirmationCode = _emailConfirmation.Code },
            CancellationToken.None));
    }

    [Fact]
    public async Task Handle_EmailIsTaken_ShouldThrow()
    {
        UserRepository.Setup(r => r.CheckIfEmailIsTakenAsync(NewEmail)).ReturnsAsync(true);

        await Assert.ThrowsAsync<BadRequestException>(() => CreateHandler().Handle(new ChangeEmailCommand
                { NewEmail = _emailConfirmation.Email, ConfirmationCode = _emailConfirmation.Code },
            CancellationToken.None));
    }

    private ChangeEmailCommandHandler CreateHandler() => new(Repository.Object, UserRepository.Object,
        EmailConfirmationRepository.Object, DefaultUserAccessor.Object, UserHelper.Object,
        CodeConfirmationHelper.Object,
        MessagePublisher.Object);

    private void Setup()
    {
        EmailConfirmationRepository.Setup(c => c.GetAsync(_emailConfirmation.Email)).ReturnsAsync(_emailConfirmation);

        CodeConfirmationHelper
            .Setup(h => h.ValidateCodeConfirmation(_emailConfirmation, _emailConfirmation.Code, out _emptyErrorMessage))
            .Returns(true);

        UserHelper.Setup(h => h.CheckUserStatusAsync(AppUserStatus.Active)).Returns(Task.CompletedTask);

        UserRepository.Setup(r => r.CheckIfEmailIsTakenAsync(NewEmail)).ReturnsAsync(false);

        UserRepository.Setup(r => r.ChangeEmailAsync(DefaultUserId, NewEmail, _emailConfirmation))
            .Returns(Task.CompletedTask);

        MessagePublisher.Setup(p => p.PersistForPublishingAsync(new UserEmailChangedMessage
        {
            UserId = DefaultUserId,
            NewEmail = NewEmail
        })).Returns(Task.CompletedTask);
    }
}