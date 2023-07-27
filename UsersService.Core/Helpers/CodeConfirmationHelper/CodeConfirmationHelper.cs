using Microsoft.Extensions.Options;
using SharedKernel.Services.AppClock;
using UsersService.Core.AppSettings;
using UsersService.Core.Resources.Users;
using UsersService.Domain.Interfaces;

namespace UsersService.Core.Helpers.CodeConfirmationHelper;

public class CodeConfirmationHelper : ICodeConfirmationHelper
{
    private readonly Random _random = new();

    private readonly IAppClock _appClock;

    private readonly CodeConfirmationSettings _codeConfirmationSettings;

    public CodeConfirmationHelper(IAppClock appClock, IOptions<CodeConfirmationSettings> codeConfirmationSettings)
    {
        _appClock = appClock;
        _codeConfirmationSettings = codeConfirmationSettings.Value;
    }

    public bool ValidateCodeConfirmation(IConfirmation? confirmation, string enteredCode, out string errorMessage)
    {
        if (confirmation is null)
        {
            errorMessage = UserResources.ConfirmationCodeWasNotSent;
            return false;
        }

        if (IsExpired(confirmation.CodeLastSentAt))
        {
            errorMessage = UserResources.ConfirmationCodeHasExpired;
            return false;
        }
        
        if (confirmation.Code != enteredCode)
        {
            errorMessage = UserResources.ConfirmationCodeIsInvalid;
            return false;
        }

        errorMessage = string.Empty;
        return true;
    }

    public void GenerateCode(IConfirmation? confirmation, out string confirmationCode, out DateTime confirmationCodeGeneratedAt)
    {
        if (confirmation is not null && (_appClock.CurrentTimestamp - confirmation.CodeGeneratedAt).TotalSeconds <
            _codeConfirmationSettings.CodeLifeTimeInSeconds)
        {
            confirmationCode = confirmation.Code;
            confirmationCodeGeneratedAt = confirmation.CodeGeneratedAt;
            return;
        }

        confirmationCode = _random.Next(0, 1000000).ToString("D6");
        confirmationCodeGeneratedAt = _appClock.CurrentTimestamp;
    }

    private bool IsExpired(DateTime generatedAt)
    {
        return (_appClock.CurrentTimestamp - generatedAt).Seconds > _codeConfirmationSettings.CodeLifeTimeInSeconds;
    }
}