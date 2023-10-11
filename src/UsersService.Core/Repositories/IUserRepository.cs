using SharedKernel.Enums;
using UsersService.Core.RequestHandlers.Users.v1.Commands.RegisterUser;
using UsersService.Core.RequestHandlers.Users.v1.Commands.UpdateUser;
using UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;
using UsersService.Core.RequestHandlers.Users.v1.Common.Responses;
using UsersService.Domain.Enums;

namespace UsersService.Core.Repositories;

public interface IUserRepository : IRepository
{
    Task<UserDto> GetAsync(Guid userId);

    Task<List<string>> GetRolesAsync(Guid userId);

    Task<string?> GetEmailAsync(Guid userId, AppUserStatus status);

    Task<bool> CheckStatusAsync(Guid userId, AppUserStatus status);

    Task<bool> ExistsAsync(Guid userId);

    Task<bool> ExistsAsync(ExternalAuthService externalAuthService, string providerKey);

    Task<bool> HasInviter(Guid userId);

    Task<Guid?> GetUserIdByConfirmedEmailAsync(string email);

    Task<Guid> GetUserIdByConfirmedPhoneNumberAsync(string phoneNumber);

    Task<Guid?> GetUserIdByLoginAsync(ExternalAuthService externalAuthService, string providerKey);

    Task<List<UserLoginDto>> GetLoginsAsync(Guid userId);

    Task<List<GetExternalAuthServiceResponse>> GetExternalAuthServicesAsync(Guid userId);

    Task<UserLoginDto?> GetLoginAsync(Guid usedId, ExternalAuthService externalAuthService);

    Task<Guid?> CreateAsync(RegisterUserCommand command, PhoneNumberConfirmationDto phoneNumberConfirmation,
        IEnumerable<string> roles, string? password = null, bool emailConfirmed = false);

    Task AddLoginAsync(Guid userId, ExternalAuthService externalAuthService, string providerKey);

    Task UpdateAsync(Guid userId, AppUserStatus status);

    Task UpdateAsync(Guid userId, DateTime lastLoggedInAt);

    Task<bool> UpdateIfActiveAsync(Guid userId, UpdateUserCommand command);

    Task<bool> RemoveLoginAsync(Guid userId, ExternalAuthService externalAuthService);

    Task ResetPasswordAsync(Guid userId, string newPassword);

    Task ConfirmEmailAsync(Guid userId, EmailConfirmationDto emailConfirmation);

    Task ChangeEmailAsync(Guid userId, string newEmail, EmailConfirmationDto emailConfirmation);

    Task ChangePhoneNumberAndUsernameAsync(Guid userId, PhoneNumberConfirmationDto phoneConfirmation);

    Task<bool> ChangePasswordAsync(Guid userId, string currentPassword, string newPassword);

    Task<bool> CheckPasswordAsync(Guid userId, string password);

    Task<bool> CheckIfEmailIsTakenAsync(string email);

    Task<bool> CheckIfPhoneNumberIsTaken(string phoneNumber);
}