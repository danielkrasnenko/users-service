using UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;

namespace UsersService.Core.Repositories;

public interface IPasswordResetByPhoneNumberConfirmationRepository : IRepository
{
    Task<PasswordResetByPhoneNumberConfirmationDto?> GetByPhoneNumberAsync(string phoneNumber);
    
    Task<PasswordResetByPhoneNumberConfirmationDto> CreateByPhoneNumberAsync(string phoneNumber, string code, DateTime codeGeneratedAt);
    
    Task<bool> UpdateByPhoneNumberAsync(string phoneNumber, string code, DateTime codeGeneratedAt);

    Task DeleteByPhoneNumberAsync(string phoneNumber);
}