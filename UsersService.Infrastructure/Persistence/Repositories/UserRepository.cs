using AutoMapper;
using AutoMapper.QueryableExtensions;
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
    
    private readonly IMapper _mapper;
    
    public UserRepository(AppDbContext context, UserManager<AppUser> userManager, IMapper mapper) : base(context)
    {
        _userManager = userManager;
        _mapper = mapper;
    }
    
    public Task<UserDto> GetAsync(Guid userId)
    {
        return Context.Users.ProjectTo<UserDto>(_mapper.ConfigurationProvider).SingleAsync(u => u.Id == userId);
    }

    public Task<string> GetEmailAsync(Guid userId)
    {
        return Context.Users.Where(u => u.Id == userId).Select(u => u.Email).SingleAsync();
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
            .Where(u => u.NormalizedEmail == email.NormalizeForDb() && u.EmailConfirmed)
            .Select(u => u.Id)
            .SingleOrDefaultAsync();
    }

    public Task<Guid> GetUserIdByConfirmedPhoneNumberAsync(string phoneNumber)
    {
        return Context.Users
            .Where(u => u.PhoneNumber == phoneNumber.FormatPhoneNumberForDb())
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
        return Context.UserLogins.Where(l => l.UserId == userId)
            .ProjectTo<UserLoginDto>(_mapper.ConfigurationProvider)
            .ToListAsync();
    }

    public Task<List<GetExternalAuthServiceResponse>> GetExternalAuthServicesAsync(Guid userId)
    {
        return Context.UserLogins.Where(l => l.UserId == userId)
            .ProjectTo<GetExternalAuthServiceResponse>(_mapper.ConfigurationProvider)
            .ToListAsync();
    }

    public Task<UserLoginDto?> GetLoginAsync(Guid userId, ExternalAuthService externalAuthService)
    {
        return Context.UserLogins
            .Where(l => l.UserId == userId && l.ExternalAuthService == externalAuthService)
            .ProjectTo<UserLoginDto>(_mapper.ConfigurationProvider)
            .SingleOrDefaultAsync();
    }

    public async Task<Guid?> CreateAsync(RegisterUserCommand command, PhoneNumberConfirmationDto phoneNumberConfirmation,
        IEnumerable<string> roles, string? password = null, bool emailIsConfirmed = false)
    {
        var user = GenerateUser(command, true, emailIsConfirmed);

        await Context.PhoneNumberConfirmations
            .Where(c => c.PhoneNumber == phoneNumberConfirmation.PhoneNumber.FormatPhoneNumberForDb())
            .DeleteAsync();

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

    public async Task AddLoginAsync(Guid userId, ExternalAuthService externalAuthService, string providerKey)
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
        
        await Context.SaveChangesAsync();
    }

    public async Task<UserDto?> UpdateAsync(Guid userId, UpdateUserCommand command)
    {
        var result = await Context.Users.Where(u => u.Id == userId).UpdateAsync(u =>
            new AppUser { Name = command.Name, Language = command.Language });

        if (result == 0)
        {
            return null;
        }

        return await Context.Users
            .Where(u => u.Id == userId)
            .ProjectTo<UserDto>(_mapper.ConfigurationProvider)
            .SingleAsync();
    }

    public Task UpdateAsync(Guid userId, DateTime lastLoggedInAt)
    {
        return Context.Users.Where(u => u.Id == userId).UpdateAsync(u => new AppUser
        {
            LastLoggedInAt = lastLoggedInAt
        });
    }

    public Task UpdateAsync(Guid userId, AppUserStatus status)
    {
        return Context.Users.Where(u => u.Id == userId).UpdateAsync(u => new AppUser
        {
            Status = status
        });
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

    public Task SetInviterAsync(Guid userId, Guid inviterId)
    {
        return Context.Users
            .Where(u => u.Id == userId)
            .UpdateAsync(u => new AppUser 
            { 
                InviterId = inviterId
            });
    }

    public async Task ConfirmEmailAsync(Guid userId, EmailConfirmationDto emailConfirmation)
    {
        await BeginTransactionAsync();

        await Context.EmailConfirmations.Where(c => c.Email == emailConfirmation.Email)
            .DeleteAsync();

        await Context.Users.Where(u => u.Id == userId)
            .UpdateAsync(u => new AppUser
            {
                EmailConfirmed = true,
                UserName = u.Email,
                NormalizedUserName = u.NormalizedEmail
            });

        await CommitTransactionAsync();
    }

    public async Task ChangeEmailAsync(Guid userId, string newEmail, EmailConfirmationDto emailConfirmation)
    {
        await BeginTransactionAsync();

        await Context.EmailConfirmations.Where(c => c.Email == emailConfirmation.Email)
            .DeleteAsync();

        await Context.Users.Where(u => u.Id == userId)
            .UpdateAsync(u => new AppUser
            {
                Email = newEmail,
                EmailConfirmed = true,
                NormalizedEmail = newEmail.NormalizeForDb(),
                UserName = newEmail,
                NormalizedUserName = newEmail.NormalizeForDb()
            });

        await CommitTransactionAsync();
    }

    public async Task ChangePhoneNumberAsync(Guid userId, PhoneNumberConfirmationDto phoneNumberConfirmation)
    {
        await BeginTransactionAsync();

        await Context.PhoneNumberConfirmations
            .Where(c => c.PhoneNumber == phoneNumberConfirmation.PhoneNumber)
            .DeleteAsync();

        await Context.Users.Where(u => u.Id == userId)
           .UpdateAsync(u => new AppUser
           {
               PhoneNumber = phoneNumberConfirmation.PhoneNumber,
               PhoneNumberConfirmed = true
           });

        await CommitTransactionAsync();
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

    public Task<bool> CheckIfEmailIsTakenAsync(string email)
    {
        return Context.Users.AnyAsync(u => u.NormalizedEmail == email.NormalizeForDb() && u.EmailConfirmed);
    }

    public Task<bool> CheckIfPhoneNumberIsTaken(string phoneNumber)
    {
        return Context.Users.AnyAsync(u =>
            u.PhoneNumber == phoneNumber.FormatPhoneNumberForDb() && u.PhoneNumberConfirmed);
    }

    public Task<bool> Exists(Guid userId)
    {
        return Context.Users.AnyAsync(u => u.Id == userId);
    }

    public Task<bool> HasInviter(Guid userId)
    {
        return Context.Users.AnyAsync(u => u.Id == userId && u.InviterId.HasValue);
    }

    private AppUser GenerateUser(RegisterUserCommand command, bool phoneNumberIsConfirmed, bool emailIsConfirmed) => new()
    {
        Name = command.Name,
        Email = command.Email,
        EmailConfirmed = emailIsConfirmed,
        PhoneNumber = command.PhoneNumber.FormatPhoneNumberForDb(),
        PhoneNumberConfirmed = phoneNumberIsConfirmed,
        Language = command.Language,
        InviterId = command.InviterId
    };
}