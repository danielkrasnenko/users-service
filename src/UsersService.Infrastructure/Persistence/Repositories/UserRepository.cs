using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SharedKernel.Enums;
using SharedKernel.Utils.Extensions;
using UsersService.Core.Repositories;
using UsersService.Core.RequestHandlers.Users.v1.Commands.RegisterUser;
using UsersService.Core.RequestHandlers.Users.v1.Commands.UpdateUser;
using UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;
using UsersService.Core.RequestHandlers.Users.v1.Common.Responses;
using UsersService.Domain.Entities;
using UsersService.Domain.Enums;
using Z.EntityFramework.Plus;

namespace UsersService.Infrastructure.Persistence.Repositories;

public class UserRepository : RepositoryBase, IUserRepository
{
    private readonly UserManager<AppUser> _userManager;

    public UserRepository(AppDbContext context, UserManager<AppUser> userManager) : base(context)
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
                Language = u.Language,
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

    public Task<string?> GetEmailAsync(Guid userId, AppUserStatus status)
    {
        return Context.Users.Where(u => u.Id == userId && u.Status == status).Select(u => u.Email)
            .FirstOrDefaultAsync();
    }

    public Task<bool> CheckStatusAsync(Guid userId, AppUserStatus status)
    {
        return Context.Users
            .Where(u => u.Id == userId)
            .Select(u => u.Status == status)
            .SingleAsync();
    }

    public async Task<Guid?> GetUserIdByConfirmedEmailAsync(string email)
    {
        return await Context.Users
            .Where(u => u.Email == email && u.EmailConfirmed)
            .Select(u => u.Id)
            .SingleOrDefaultAsync();
    }

    public Task<Guid> GetUserIdByConfirmedPhoneNumberAsync(string phoneNumber)
    {
        return Context.Users
            .Where(u => u.PhoneNumber == phoneNumber)
            .Select(u => u.Id)
            .SingleAsync();
    }

    public async Task<Guid?> GetUserIdByLoginAsync(ExternalAuthService externalAuthService, string providerKey)
    {
        return await Context.UserLogins
            .Where(userLogin => userLogin.ExternalAuthService == externalAuthService
                                && userLogin.ProviderKey == providerKey)
            .Select(l => l.UserId)
            .SingleOrDefaultAsync();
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
            .SingleOrDefaultAsync();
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

    public Task<bool> HasInviter(Guid userId)
    {
        return Context.Users.AnyAsync(u => u.Id == userId && u.InviterId.HasValue);
    }

    public async Task<Guid?> CreateAsync(RegisterUserCommand command, PhoneNumberConfirmationDto phoneNumberConfirmation,
        IEnumerable<string> roles, string? password = null, bool emailConfirmed = false)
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
        var userLogin = new AppUserLogin
        {
            UserId = userId,
            ExternalAuthService = externalAuthService,
            ProviderKey = providerKey,
            LoginProvider = externalAuthService.GetEnumDescription(),
            ProviderDisplayName = externalAuthService.GetEnumDescription()
        };

        Context.UserLogins.Add(userLogin);

        return Context.SaveChangesAsync();
    }

    public Task UpdateAsync(Guid userId, AppUserStatus status)
    {
        return Context.Users.Where(u => u.Id == userId)
            .ExecuteUpdateAsync(c => c.SetProperty(u => u.Status, status));
    }

    public Task UpdateAsync(Guid userId, DateTime lastLoggedInAt)
    {
        return Context.Users.Where(u => u.Id == userId).UpdateAsync(u => new AppUser
        {
            LastLoggedInAt = lastLoggedInAt
        });
    }

    public async Task<bool> UpdateIfActiveAsync(Guid userId, UpdateUserCommand command)
    {
        return await Context.Users.Where(u => u.Id == userId && u.Status == AppUserStatus.Active)
            .ExecuteUpdateAsync(c => c
                .SetProperty(u => u.Name, command.Name)
                .SetProperty(u => u.Language, command.Language)) > 0;
    }

    public async Task<bool> RemoveLoginAsync(Guid userId, ExternalAuthService externalAuthService)
    {
        return await Context.UserLogins
            .Where(l => l.UserId == userId && l.ExternalAuthService == externalAuthService)
            .DeleteAsync() > 0;
    }

    public async Task ResetPasswordAsync(Guid userId, string newPassword)
    {
        var user = await Context.Users.SingleAsync(u => u.Id == userId);
        
        var hash = _userManager.PasswordHasher.HashPassword(user, newPassword);
        user.PasswordHash = hash;

        await Context.SaveChangesAsync();
    }

    public Task ConfirmEmailAsync(Guid userId, EmailConfirmationDto emailConfirmation)
    {
        return Context.Users.Where(u => u.Id == userId)
            .UpdateAsync(u => new AppUser
            {
                EmailConfirmed = true
            });
    }

    public Task ChangeEmailAsync(Guid userId, string newEmail, EmailConfirmationDto emailConfirmation)
    {
        return Context.Users.Where(u => u.Id == userId)
            .UpdateAsync(u => new AppUser
            {
                Email = newEmail,
                EmailConfirmed = true
            });
    }

    public Task ChangePhoneNumberAndUsernameAsync(Guid userId, PhoneNumberConfirmationDto phoneNumberConfirmation)
    {
        return Context.Users.Where(u => u.Id == userId)
           .UpdateAsync(u => new AppUser
           {
               PhoneNumber = phoneNumberConfirmation.PhoneNumber,
               PhoneNumberConfirmed = true,
               UserName = phoneNumberConfirmation.PhoneNumber,
               NormalizedUserName = phoneNumberConfirmation.PhoneNumber.Normalize()
           });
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

    private AppUser GenerateUser(RegisterUserCommand command, bool phoneNumberConfirmed, bool emailConfirmed) => new()
    {
        Name = command.Name,
        UserName = command.PhoneNumber,
        Email = command.Email,
        EmailConfirmed = emailConfirmed,
        PhoneNumber = command.PhoneNumber,
        PhoneNumberConfirmed = phoneNumberConfirmed,
        Language = command.Language,
        InviterId = command.InviterId,
        RegisteredAt = command.RegisteredAt,
        LastLoggedInAt = command.LastLoggedInAt
    };
}