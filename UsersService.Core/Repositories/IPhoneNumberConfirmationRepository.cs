using UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;

namespace UsersService.Core.Repositories;

public interface IPhoneNumberConfirmationRepository : IRepository
{
    Task<PhoneNumberConfirmationDto?> GetAsync(string phoneNumber);

    Task<PhoneNumberConfirmationDto> CreateAsync(string phoneNumber, string code, DateTime codeGeneratedAt);
    
    Task<bool> UpdateAsync(string phoneNumber, string code, DateTime codeGeneratedAt);

    Task MarkPhoneNumberAsInvalid(string phoneNumber);

    Task DeleteAsync(string phoneNumber);
}