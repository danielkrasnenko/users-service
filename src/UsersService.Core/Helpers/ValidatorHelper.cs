using System.Net;
using FluentValidation;
using PhoneNumbers;
using SharedKernel.EntityConfigurationConstants;
using SharedKernel.Enums;
using SharedKernel.Utils.Extensions;
using SharedKernel.Utils.Helpers;
using UsersService.Core.Resources.Users;
using UsersService.Domain.EntityConfigurationConstants;
using UsersService.Domain.Enums;

namespace UsersService.Core.Helpers;

public static class ValidatorHelper
{
    public static void ValidateString<TType>(this IRuleBuilderInitial<TType, string> source, int maxLength) where TType : class
    {
        source
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(UserResources.DataIsInvalid)
            .MaximumLength(maxLength).WithMessage(UserResources.DataIsInvalid);
    }

    public static void ValidateLanguage<TType>(this IRuleBuilderInitial<TType, Language> source) where TType : class
    {
        source
            .Cascade(CascadeMode.Stop)
            .IsInEnum().WithMessage(UserResources.DataIsInvalid)
            .Must(lang => LanguagesHelper.SupportedLanguages.Contains(lang))
            .WithMessage(UserResources.DataIsInvalid);
    }

    public static void ValidatePassword<TType>(this IRuleBuilderInitial<TType, string> source) where TType : class
    {
        source.Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(UserResources.DataIsInvalid)
            .MinimumLength(AppUserConfigurationConstants.PasswordMinLength).WithMessage(UserResources.DataIsInvalid)
            .MaximumLength(AppUserConfigurationConstants.PasswordMaxLength).WithMessage(UserResources.DataIsInvalid)
            .Must(p => p.Any(char.IsUpper)).WithMessage(UserResources.DataIsInvalid)
            .Must(p => p.Any(char.IsLower)).WithMessage(UserResources.DataIsInvalid)
            .Must(p => p.Any(char.IsDigit)).WithMessage(UserResources.DataIsInvalid);
    }
    
    public static void ValidatePassword<TType>(this IRuleBuilderInitial<TType, string?> source, Func<TType, bool> condition) where TType : class
    {
        source.Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(UserResources.DataIsInvalid)
            .MinimumLength(AppUserConfigurationConstants.PasswordMinLength).WithMessage(UserResources.DataIsInvalid)
            .MaximumLength(AppUserConfigurationConstants.PasswordMaxLength).WithMessage(UserResources.DataIsInvalid)
            .Must(p => p.Any(char.IsUpper)).WithMessage(UserResources.DataIsInvalid)
            .Must(p => p.Any(char.IsLower)).WithMessage(UserResources.DataIsInvalid)
            .Must(p => p.Any(char.IsDigit)).WithMessage(UserResources.DataIsInvalid)
            .When(condition);
    }

    public static void ValidatePhoneNumber<TType>(this IRuleBuilderInitial<TType, string> source) where TType : class
    {
        source.Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(UserResources.PhoneNumberIsInvalid)
            .MaximumLength(CommonConfigurationConstants.PhoneNumberMaxLength).WithMessage(UserResources.PhoneNumberIsInvalid)
            .Must(StringExtensions.IsPhoneNumber).WithMessage(UserResources.PhoneNumberIsInvalid)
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
            }).WithMessage(UserResources.PhoneNumberIsInvalid);
    }
    
    public static void ValidateEmail<TType>(this IRuleBuilderInitial<TType, string> source) where TType : class
    {
        source.Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(UserResources.EmailIsInvalid)
            .MaximumLength(CommonConfigurationConstants.EmailMaxLength).WithMessage(UserResources.EmailIsInvalid)
            .EmailAddress().WithMessage(UserResources.EmailIsInvalid);
    }
    
    public static void ValidateConfirmationCode<TType>(this IRuleBuilderInitial<TType, string> source) where TType : class
    {
        source
            .Must(code => code.All(char.IsDigit) && code.Length == ConfirmationConfigurationConstants.CodeLength)
            .WithMessage(UserResources.DataIsInvalid);
    }
    
    public static void ValidateExternalAuthService<TType>(this IRuleBuilderInitial<TType, ExternalAuthService> source) where TType : class
    {
        source
            .NotEmpty().WithMessage(UserResources.DataIsInvalid)
            .IsInEnum().WithMessage(UserResources.DataIsInvalid);
    }
    
    public static void ValidateExternalAuthService<TType>(this IRuleBuilderInitial<TType, ExternalAuthService?> source, Func<TType, bool> condition) where TType : class
    {
        source
            .NotNull().WithMessage(UserResources.DataIsInvalid)
            .IsInEnum().WithMessage(UserResources.DataIsInvalid)
            .When(condition);
    }

    public static void ValidateAuthorizationCode<TType>(this IRuleBuilderInitial<TType, string> source) where TType : class
    {
        source
            .NotEmpty().WithMessage(UserResources.DataIsInvalid);
    }
    
    public static void ValidateAuthorizationCode<TType>(this IRuleBuilderInitial<TType, string?> source, Func<TType, bool> condition) where TType : class
    {
        source
            .NotEmpty().WithMessage(UserResources.DataIsInvalid)
            .When(condition);
    }

    public static void ValidateId<TType, TValue>(this IRuleBuilderInitial<TType, TValue> source) where TType : class where TValue : struct
    {
        source.NotEmpty().WithMessage(UserResources.DataIsInvalid);
    }
    
    public static void ValidateId<TType, TValue>(this IRuleBuilderInitial<TType, TValue?> source) where TType : class where TValue : struct
    {
        source.Must(v => !v.HasValue || !default(TValue).Equals(v.Value)).WithMessage(UserResources.DataIsInvalid);
    }

    public static void ValidateIpAddress<TType>(this IRuleBuilderInitial<TType, IPAddress> source) where TType : class
    {
        source.NotEmpty().WithMessage(UserResources.DataIsInvalid);
    }
}