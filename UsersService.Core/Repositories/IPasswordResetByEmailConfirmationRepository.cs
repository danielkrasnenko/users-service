using UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;

namespace UsersService.Core.Repositories;

public interface IPasswordResetByEmailConfirmationRepository : IRepository
{
    Task<PasswordResetByEmailConfirmationDto?> GetByEmailAsync(string email);
    
    Task<PasswordResetByEmailConfirmationDto> CreateByEmailAsync(string email, string code, DateTime codeGeneratedAt);
    
    Task<bool> UpdateByEmailAsync(string email, string code, DateTime codeGeneratedAt);

    Task DeleteByEmailAsync(string email);
}