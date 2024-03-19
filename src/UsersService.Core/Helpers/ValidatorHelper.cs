using FluentValidation;
using PhoneNumbers;
using SharedKernel.EntityConfigurationConstants;
using SharedKernel.Enums;
using SharedKernel.Extensions;
using SharedKernel.Helpers;
using UsersService.Core.Resources.Validators;
using UsersService.Domain.EntityConfigurationConstants;
using UsersService.Domain.Enums;

namespace UsersService.Core.Helpers;

public static class ValidatorHelper
{
    public static void ValidateName<TType>(this IRuleBuilderInitial<TType, string> source) where TType : class
    {
        source
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidatorResources.NameIsRequired)
            .MaximumLength(CommonConfigurationConstants.NameMaxLength).WithMessage(ValidatorResources.NameIsTooLong);
    }

    public static void ValidateDeviceName<TType>(this IRuleBuilderInitial<TType, string> source) where TType : class
    {
        source
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidatorResources.DeviceNameIsRequired)
            .MaximumLength(RefreshTokenConfigurationConstants.DeviceNameMaxLength)
            .WithMessage(ValidatorResources.DeviceNameIsTooLong);
    }

    public static void ValidateApplicationLanguage<TType>(this IRuleBuilderInitial<TType, AppLanguage> source) where TType : class
    {
        source
            .Cascade(CascadeMode.Stop)
            .IsInEnum().WithMessage(ValidatorResources.InvalidAppLanguage);
    }

    public static void ValidatePassword<TType>(this IRuleBuilderInitial<TType, string?> source, Func<TType, bool>? condition = null) where TType : class
    {
        condition ??= _ => true;

        source.Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidatorResources.PasswordIsRequired)
            .MinimumLength(UserConfigurationConstants.PasswordMinLength).WithMessage(ValidatorResources.PasswordIsTooShort)
            .MaximumLength(UserConfigurationConstants.PasswordMaxLength).WithMessage(ValidatorResources.PasswordIsTooLong)
            .Must(p => p.Any(char.IsLower)).WithMessage(ValidatorResources.PasswordWithoutLowerCaseLetters)
            .Must(p => p.Any(char.IsUpper)).WithMessage(ValidatorResources.PasswordWithoutUpperCaseLetters)
            .Must(p => p.Any(char.IsDigit)).WithMessage(ValidatorResources.PasswordWithoutDigits)
            .When(condition);
    }

    public static void ValidatePhoneNumber<TType>(this IRuleBuilderInitial<TType, string> source) where TType : class
    {
        source.Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidatorResources.PhoneNumberIsRequired)
            .MaximumLength(CommonConfigurationConstants.PhoneNumberMaxLength).WithMessage(ValidatorResources.PhoneNumberIsTooLong)
            .Must(StringExtensions.IsPhoneNumber).WithMessage(ValidatorResources.PhoneNumberIsInvalid)
            .Must(rawPhoneNumber =>
            {
                try
                {
                    var util = PhoneNumberUtil.GetInstance();
                    var parsedPhoneNumber = util.Parse(rawPhoneNumber, null);

                    return parsedPhoneNumber is not null;
                }
                catch (NumberParseException)
                {
                    return false;
                }
            }).WithMessage(ValidatorResources.PhoneNumberIsInvalid);
    }

    public static void ValidateEmail<TType>(this IRuleBuilderInitial<TType, string> source) where TType : class
    {
        source.Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidatorResources.EmailIsRequired)
            .MaximumLength(CommonConfigurationConstants.EmailMaxLength).WithMessage(ValidatorResources.EmailIsTooLong)
            .EmailAddress().WithMessage(ValidatorResources.EmailIsInvalid);
    }

    public static void ValidateConfirmationCode<TType>(this IRuleBuilderInitial<TType, string> source) where TType : class
    {
        source
            .Must(code => code.All(char.IsDigit) && code.Length == ConfirmationConfigurationConstants.CodeLength)
            .WithMessage(ValidatorResources.ConfirmationCodeIsInvalid);
    }

    public static void ValidateExternalAuthService<TType>(this IRuleBuilderInitial<TType, ExternalAuthService> source) where TType : class
    {
        source.Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidatorResources.ExternalAuthServiceIsInvalid)
            .IsInEnum().WithMessage(ValidatorResources.ExternalAuthServiceIsInvalid);
    }

    public static void ValidateExternalAuthService<TType>(this IRuleBuilderInitial<TType, ExternalAuthService?> source, Func<TType, bool>? condition = null) where TType : class
    {
        condition ??= _ => true;

        source.Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidatorResources.ExternalAuthServiceIsInvalid)
            .IsInEnum().WithMessage(ValidatorResources.ExternalAuthServiceIsInvalid)
            .When(condition);
    }

    public static void ValidateAccessToken<TType>(this IRuleBuilderInitial<TType, string> source) where TType : class
    {
        source.NotEmpty().WithMessage(ValidatorResources.AccessTokenIsRequired);
    }

    public static void ValidateRefreshToken<TType>(this IRuleBuilderInitial<TType, string> source) where TType : class
    {
        source.NotEmpty().WithMessage(ValidatorResources.RefreshTokenIsRequired);
    }

    public static void ValidateAuthorizationCode<TType>(this IRuleBuilderInitial<TType, string?> source, Func<TType, bool>? condition = null) where TType : class
    {
        condition ??= _ => true;

        source
            .NotEmpty().WithMessage(ValidatorResources.AuthorazationCodeIsRequired)
            .When(condition);
    }

    public static void ValidateId<TType, TValue>(this IRuleBuilderInitial<TType, TValue> source) where TType : class where TValue : struct
    {
        source.NotEmpty().WithMessage(ValidatorResources.IdIsInvalid);
    }

    public static void ValidateId<TType, TValue>(this IRuleBuilderInitial<TType, TValue?> source) where TType : class where TValue : struct
    {
        source.Must(v => !v.HasValue || !default(TValue).Equals(v.Value)).WithMessage(ValidatorResources.IdIsInvalid);
    }
}