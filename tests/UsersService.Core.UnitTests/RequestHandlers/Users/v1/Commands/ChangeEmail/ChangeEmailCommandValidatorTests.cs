using FluentValidation.Results;
using UsersService.Core.RequestHandlers.Users.v1.Commands.ChangeEmail;

namespace UsersService.Core.UnitTests.RequestHandlers.Users.v1.Commands.ChangeEmail;

public class ChangeEmailCommandValidatorTests
{
    [Fact]
    public void Validate_ProvidedDataIsValid_ValidationPassed()
    {
        var result = PerformValidation(GenerateCommand());

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_EmailIsInvalid_ValidationFails()
    {
        var result = PerformValidation(GenerateCommand(newEmail: "wrong_email.com"));

        Assert.False(result.IsValid);
    }

    [Theory]
    [InlineData("1")]
    [InlineData("333")]
    [InlineData("7777777")]
    public void Validate_ConfirmationCodeIsInvalid_ValidationFails(string confirmationCode)
    {
        var result = PerformValidation(GenerateCommand(confirmationCode: confirmationCode));

        Assert.False(result.IsValid);
    }

    private ChangeEmailCommand GenerateCommand(string newEmail = "some@gmail.com",
        string confirmationCode = "666666") => new()
    {
        NewEmail = newEmail,
        ConfirmationCode = confirmationCode
    };

    private ValidationResult PerformValidation(ChangeEmailCommand command) =>
        new ChangeEmailCommandValidator().Validate(command);
}