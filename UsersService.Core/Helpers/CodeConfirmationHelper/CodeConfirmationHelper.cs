using UsersService.Core.Exceptions.Base;
using UsersService.Core.Resources.Users;
using UsersService.Core.Services.CodeConfirmationService;
using UsersService.Domain.Interfaces;

namespace UsersService.Core.Helpers.CodeConfirmationHelper;

public class CodeConfirmationHelper : ICodeConfirmationHelper
{
    private readonly ICodeConfirmationService _codeConfirmationService;

    public CodeConfirmationHelper(ICodeConfirmationService codeConfirmationService)
    {
        _codeConfirmationService = codeConfirmationService;
    }

    public bool ValidateCodeConfirmation(IConfirmation? confirmation, string enteredCode, out string errorMessage)
    {
        if (confirmation is null)
        {
            errorMessage = UserResources.ConfirmationCodeWasNotSent;
            return false;
        }

        if (_codeConfirmationService.IsExpired(confirmation.CodeGeneratedAt))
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
    
    public bool GenerateCode(IConfirmation? confirmation, out string confirmationCode,
        out DateTime confirmationCodeGeneratedAt, out string errorMessage)
    {
        var (result, timeTillNextGeneration) = _codeConfirmationService.TryGenerate(confirmation?.CodeGeneratedAt,
            confirmation?.CodeGenerationsCount ?? 0, out confirmationCode, out confirmationCodeGeneratedAt);

        switch (result)
        {
            case CodeGenerationResult.Ok:
                errorMessage = string.Empty;
                return true;
            case CodeGenerationResult.ShortIntervalExceeded:
                errorMessage = string.Format(UserResources.CouldNotGenerateConfirmationCodeInShortInterval,
                    timeTillNextGeneration);
                return false;
            case CodeGenerationResult.LongIntervalExceeded:
                errorMessage = string.Format(UserResources.CouldNotGenerateConfirmationCodeInLongInterval,
                    timeTillNextGeneration);
                return false;
            default:
                throw new BaseException();
        }
    }
}