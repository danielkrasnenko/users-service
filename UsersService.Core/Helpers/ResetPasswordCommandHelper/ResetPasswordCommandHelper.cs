using UsersService.Core.Repositories;
using UsersService.Core.Resources.Users;
using UsersService.Domain.Interfaces;

namespace UsersService.Core.Helpers.ResetPasswordCommandHelper;

public class ResetPasswordCommandHelper : IResetPasswordCommandHelper
{
    private readonly IUserRepository _userRepository;

    public ResetPasswordCommandHelper(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public static bool ValidateConfirmationCode(IConfirmation? confirmation, string enteredCode, out string errorMessage)
    {
        if (confirmation is null)
        {
            errorMessage = UserResources.ConfirmationCodeWasNotSent;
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

    public async Task ResetPasswordAsync(Guid userId, string newPassword)
    {
        await _userRepository.ResetPasswordAsync(userId, newPassword);
    }
}