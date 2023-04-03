using UsersService.Domain.Interfaces;

namespace UsersService.Core.Helpers.CodeConfirmationHelper;

public interface ICodeConfirmationHelper
{
    bool ValidateCodeConfirmation(IConfirmation? confirmation, string enteredCode, out string errorMessage);

    bool GenerateCode(IConfirmation? confirmation, out string confirmationCode,
        out DateTime confirmationCodeGeneratedAt, out string errorMessage);
}