using FluentValidation.Results;
using UsersService.Core.RequestHandlers.Users.v1.Commands.ChangePassword;
using UsersService.Core.UnitTests.Common;
using UsersService.Core.UnitTests.Common.Base;

namespace UsersService.Core.UnitTests.RequestHandlers.Users.v1.Commands.ChangePassword;

public class ChangePasswordCommandValidatorTests : TestsBase
{
    private const string CurrentPassword = "hey123HEY#";

    private const string NewPassword = "pro123PRO#";

    [Fact]
    public void Validate_ProvidedDataIsValid_ValidationPassed()
    {
        var result = PerformValidation(GenerateCommand());

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData(WrongPasswords.Empty)]
    [InlineData(WrongPasswords.OnlyLowercase)]
    [InlineData(WrongPasswords.OnlyUppercase)]
    [InlineData(WrongPasswords.OnlyDigits)]
    [InlineData(WrongPasswords.OnlyLowercaseAndUppercase)]
    [InlineData(WrongPasswords.OnlyLowercaseAndDigits)]
    [InlineData(WrongPasswords.OnlyUppercaseAndDigits)]
    [InlineData(WrongPasswords.TooShort)]
    [InlineData(WrongPasswords.TooLong)]
    public void Validate_CurrentPasswordIsInvalid_ValidationFails(string currentPassword)
    {
        var result = PerformValidation(GenerateCommand(currentPassword: currentPassword));

        Assert.False(result.IsValid);
    }

    [Theory]
    [InlineData(WrongPasswords.Empty)]
    [InlineData(WrongPasswords.OnlyLowercase)]
    [InlineData(WrongPasswords.OnlyUppercase)]
    [InlineData(WrongPasswords.OnlyDigits)]
    [InlineData(WrongPasswords.OnlyLowercaseAndUppercase)]
    [InlineData(WrongPasswords.OnlyLowercaseAndDigits)]
    [InlineData(WrongPasswords.OnlyUppercaseAndDigits)]
    [InlineData(WrongPasswords.TooShort)]
    [InlineData(WrongPasswords.TooLong)]
    public void Validate_NewPasswordIsInvalid_ValidationFails(string newPassword)
    {
        var result = PerformValidation(GenerateCommand(newPassword: newPassword));

        Assert.False(result.IsValid);
    }

    [Fact]
    public void Validate_NewPasswordAndConfirmNewPasswordDoNotMatch_ValidationFails()
    {
        var result = PerformValidation(GenerateCommand(newPassword: "io123io", confirmNewPassword: "op12op"));

        Assert.False(result.IsValid);
    }

    private ChangePasswordCommand GenerateCommand(string currentPassword = CurrentPassword,
        string confirmNewPassword = NewPassword, string newPassword = NewPassword) => new ChangePasswordCommand
    {
        CurrentPassword = currentPassword,
        ConfirmNewPassword = confirmNewPassword,
        NewPassword = newPassword
    };

    private ValidationResult PerformValidation(ChangePasswordCommand command) =>
        new ChangePasswordCommandValidator().Validate(command);
}