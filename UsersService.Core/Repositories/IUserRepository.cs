using Microsoft.AspNetCore.Identity;
using UsersService.Domain.Entities;

namespace UsersService.Core.Repositories;

public interface IUserRepository : IRepository
{
    Task<AppUser> FindByEmailAsync(string email);
    
    Task<AppUser> FindByLoginAsync(string loginProvider, string providerKey);

    Task<IdentityResult> CreateAsync(AppUser user);
    
    Task<IdentityResult> CreateAsync(AppUser user, string password);

    Task<bool> CheckPasswordAsync(AppUser user, string password);

    Task<IdentityResult> AddToRoleAsync(AppUser user, string role);
}