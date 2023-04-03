namespace UsersService.Core.Helpers.ResetPasswordCommandHelper;

public interface IResetPasswordCommandHelper
{
    Task ResetPasswordAsync(Guid userId, string newPassword);
}