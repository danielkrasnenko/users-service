using FluentValidation.Results;
using UsersService.Core.RequestHandlers.Users.v1.Commands.BlockUser;
using UsersService.Core.UnitTests.Common.Base;

namespace UsersService.Core.UnitTests.RequestHandlers.Users.v1.Commands.BlockUser;

public class BlockUserCommandValidatorTests : TestsBase
{
    [Fact]
    public void Validate_ProvidedDataIsValid_ValidationPassed()
    {
        var result = PerformValidation(new BlockUserCommand { UserIdForBlocking = Guid.NewGuid() });

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_ProvidedDefaultUserIdForBlocking_ValidationFails()
    {
        var result = PerformValidation(new BlockUserCommand { UserIdForBlocking = Guid.Empty });

        Assert.False(result.IsValid);
    }

    private ValidationResult PerformValidation(BlockUserCommand command) =>
        new BlockUserCommandValidator().Validate(command);
}