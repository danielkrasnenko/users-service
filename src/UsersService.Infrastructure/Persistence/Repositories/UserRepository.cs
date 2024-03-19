using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SharedKernel.Enums;
using SharedKernel.Extensions;
using UsersService.Core.Common.Dtos;
using UsersService.Core.Repositories;
using UsersService.Core.RequestHandlers.Users.v1.Commands.RegisterUser;
using UsersService.Core.RequestHandlers.Users.v1.Commands.UpdateUser;
using UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;
using UsersService.Core.RequestHandlers.Users.v1.Common.Responses;
using UsersService.Domain.Entities;
using UsersService.Domain.Enums;

namespace UsersService.Infrastructure.Persistence.Repositories;

public class UserRepository : RepositoryBase, IUserRepository
{
    private readonly UserManager<User> _userManager;

    public UserRepository(AppDbContext context, UserManager<User> userManager) : base(context)
    {
        _userManager = userManager;
    }

    public Task<UserDto> GetAsync(Guid userId)
    {
        return Context.Users
            .Select(u => new UserDto
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email,
                EmailConfirmed = u.EmailConfirmed,
                PhoneNumber = u.PhoneNumber,
                PhoneNumberConfirmed = u.PhoneNumberConfirmed,
                Status = u.Status,
                AppLanguage = u.AppLanguage,
                RegisteredAt = u.RegisteredAt,
                InviterId = u.InviterId,
                Roles = u.UserRoles.Select(r => r.Role.Name).ToList()
            })
            .SingleAsync(u => u.Id == userId);
    }

    public Task<List<string>> GetRolesAsync(Guid userId)
    {
        return Context.UserRoles.Where(r => r.UserId == userId)
            .Select(r => r.Role.Name)
            .ToListAsync();
    }

    public Task<UserStateWithEmailDto> GetStateDataWithEmailAsync(Guid userId)
    {
        return Context.Users
            .Where(u => u.Id == userId)
            .Select(u => new UserStateWithEmailDto
            {
                Id = u.Id,
                Email = u.Email,
                Status = u.Status
            })
            .FirstAsync();
    }

    public Task<UserStatus> GetStatusAsync(Guid userId)
    {
        return Context.Users
            .Where(u => u.Id == userId)
            .Select(u => u.Status)
            .FirstAsync();
    }

    public async Task<Guid?> GetUserIdByConfirmedEmailAsync(string email)
    {
        return await Context.Users
            .Where(u => u.Email == email && u.EmailConfirmed)
            .Select(u => u.Id)
            .Cast<Guid?>()
            .FirstOrDefaultAsync();
    }

    public Task<Guid> GetUserIdByConfirmedPhoneNumberAsync(string phoneNumber)
    {
        return Context.Users
            .Where(u => u.PhoneNumber == phoneNumber)
            .Select(u => u.Id)
            .FirstAsync();
    }

    public async Task<Guid?> GetUserIdByLoginAsync(ExternalAuthService externalAuthService, string providerKey)
    {
        return await Context.UserLogins
            .Where(userLogin => userLogin.ExternalAuthService == externalAuthService
                                && userLogin.ProviderKey == providerKey)
            .Select(l => l.UserId)
            .Cast<Guid?>()
            .FirstOrDefaultAsync();
    }

    public Task<List<UserLoginDto>> GetLoginsAsync(Guid userId)
    {
        return Context.UserLogins
            .Where(l => l.UserId == userId)
            .Select(l => new UserLoginDto
            {
                ExternalAuthService = l.ExternalAuthService,
                LoginProvider = l.LoginProvider,
                ProviderKey = l.ProviderKey,
                ProviderDisplayName = l.ProviderDisplayName
            })
            .ToListAsync();
    }

    public Task<List<GetExternalAuthServiceResponse>> GetExternalAuthServicesAsync(Guid userId)
    {
        return Context.UserLogins.Where(l => l.UserId == userId)
            .Select(l => new GetExternalAuthServiceResponse
            {
                ExternalAuthService = l.ExternalAuthService,
                ProviderDisplayName = l.ProviderDisplayName
            })
            .ToListAsync();
    }

    public Task<UserLoginDto?> GetLoginAsync(Guid userId, ExternalAuthService externalAuthService)
    {
        return Context.UserLogins
            .Where(l => l.UserId == userId && l.ExternalAuthService == externalAuthService)
            .Select(l => new UserLoginDto
            {
                ExternalAuthService = l.ExternalAuthService,
                LoginProvider = l.LoginProvider,
                ProviderKey = l.ProviderKey,
                ProviderDisplayName = l.ProviderDisplayName
            })
            .FirstOrDefaultAsync();
    }

    public Task<bool> CheckIfEmailIsTakenAsync(string email)
    {
        return Context.Users.AnyAsync(u => u.Email == email && u.EmailConfirmed);
    }

    public Task<bool> CheckIfPhoneNumberIsTaken(string phoneNumber)
    {
        return Context.Users.AnyAsync(u => u.PhoneNumber == phoneNumber && u.PhoneNumberConfirmed);
    }

    public Task<bool> ExistsAsync(Guid userId)
    {
        return Context.Users.AnyAsync(u => u.Id == userId);
    }

    public Task<bool> ExistsAsync(ExternalAuthService externalAuthService, string providerKey)
    {
        return Context.UserLogins
            .AnyAsync(userLogin => userLogin.ExternalAuthService == externalAuthService
                                   && userLogin.ProviderKey == providerKey);
    }

    public async Task<Guid?> CreateAsync(RegisterUserCommand command, IEnumerable<string> roles,
        string? password = null, bool emailConfirmed = false)
    {
        var user = GenerateUser(command, true, emailConfirmed);

        var result = password is null
            ? await _userManager.CreateAsync(user)
            : await _userManager.CreateAsync(user, password);

        if (!result.Succeeded)
        {
            return null;
        }

        result = await _userManager.AddToRolesAsync(user, roles);

        if (!result.Succeeded)
        {
            return null;
        }

        return user.Id;
    }

    public Task AddLoginAsync(Guid userId, ExternalAuthService externalAuthService, string providerKey)
    {
        var userLogin = new UserLogin
        {
            UserId = userId,
            ExternalAuthService = externalAuthService,
            ProviderKey = providerKey,
            LoginProvider = externalAuthService.GetDescription(),
            ProviderDisplayName = externalAuthService.GetDescription()
        };

        Context.UserLogins.Add(userLogin);

        return Context.SaveChangesAsync();
    }

    public Task UpdateAsync(Guid userId, UserStatus status)
    {
        return Context.Users
            .Where(u => u.Id == userId)
            .ExecuteUpdateAsync(calls => calls.SetProperty(u => u.Status, status));
    }

    public Task UpdateAsync(Guid userId, DateTime lastLoggedInAt)
    {
        return Context.Users
            .Where(u => u.Id == userId)
            .ExecuteUpdateAsync(calls => calls.SetProperty(u => u.LastLoggedInAt, lastLoggedInAt));
    }

    public async Task<bool> UpdateIfActiveAsync(Guid userId, UpdateUserCommand command)
    {
        return await Context.Users.Where(u => u.Id == userId && u.Status == UserStatus.Active)
            .ExecuteUpdateAsync(calls => calls
                .SetProperty(u => u.Name, command.Name)
                .SetProperty(u => u.AppLanguage, command.AppLanguage)
            ) > 0;
    }

    public async Task<bool> RemoveLoginAsync(Guid userId, ExternalAuthService externalAuthService)
    {
        return await Context.UserLogins
            .Where(l => l.UserId == userId && l.ExternalAuthService == externalAuthService)
            .ExecuteDeleteAsync() > 0;
    }

    public async Task ResetPasswordAsync(Guid userId, string newPassword)
    {
        var user = await Context.Users.SingleAsync(u => u.Id == userId);

        var hash = _userManager.PasswordHasher.HashPassword(user, newPassword);
        user.PasswordHash = hash;

        await Context.SaveChangesAsync();
    }

    public Task MarkEmailAsConfirmedAsync(Guid userId)
    {
        return Context.Users
            .Where(u => u.Id == userId)
            .ExecuteUpdateAsync(calls => calls.SetProperty(u => u.EmailConfirmed, true));
    }

    public Task ChangeEmailAsync(Guid userId, string newEmail)
    {
        return Context.Users
            .Where(u => u.Id == userId)
            .ExecuteUpdateAsync(calls => calls
                .SetProperty(u => u.Email, newEmail)
                .SetProperty(u => u.EmailConfirmed, true)
            );
    }

    public Task ChangePhoneNumberAndUsernameAsync(Guid userId, PhoneNumberConfirmationDto phoneNumberConfirmation, string username)
    {
        return Context.Users
            .Where(u => u.Id == userId)
            .ExecuteUpdateAsync(calls => calls
                .SetProperty(u => u.PhoneNumber, phoneNumberConfirmation.PhoneNumber)
                .SetProperty(u => u.PhoneNumberConfirmed, true)
                .SetProperty(u => u.UserName, username)
                .SetProperty(u => u.NormalizedUserName, username.Normalize())
            );
    }

    public async Task<bool> ChangePasswordAsync(Guid userId, string currentPassword, string newPassword)
    {
        var user = await Context.Users.SingleAsync(u => u.Id == userId);

        return (await _userManager.ChangePasswordAsync(user, currentPassword, newPassword)).Succeeded;
    }

    public async Task<bool> CheckPasswordAsync(Guid userId, string password)
    {
        var user = await Context.Users.SingleAsync(u => u.Id == userId);

        return await _userManager.CheckPasswordAsync(user, password);
    }

    private User GenerateUser(RegisterUserCommand command, bool phoneNumberConfirmed, bool emailConfirmed) => new()
    {
        Name = command.Name,
        UserName = command.Username,
        Email = command.Email,
        EmailConfirmed = emailConfirmed,
        PhoneNumber = command.PhoneNumber,
        PhoneNumberConfirmed = phoneNumberConfirmed,
        Status = command.Status,
        AppLanguage = command.AppLanguage,
        InviterId = command.InviterId,
        RegisteredAt = command.RegisteredAt,
        LastLoggedInAt = command.LastLoggedInAt
    };
}