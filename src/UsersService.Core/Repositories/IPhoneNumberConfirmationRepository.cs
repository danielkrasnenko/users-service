using UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;

namespace UsersService.Core.Repositories;

public interface IPhoneNumberConfirmationRepository : IRepository
{
    Task<PhoneNumberConfirmationDto?> GetAsync(string phoneNumber);

    Task<PhoneNumberConfirmationDto> CreateAsync(string phoneNumber, string code, DateTime codeGeneratedAt,
        DateTime createdAt, DateTime codeLastSentAt);

    Task<bool> UpdateAsync(string phoneNumber, string code, DateTime codeGeneratedAt, DateTime codeLastSentAt);

    Task<bool> UpdateAsync(string phoneNumber, string code, DateTime codeGeneratedAt, DateTime codeLastSentAt,
        int codeSentCount);

    Task MarkPhoneNumberAsInvalid(string phoneNumber);

    Task DeleteAsync(string phoneNumber);
}