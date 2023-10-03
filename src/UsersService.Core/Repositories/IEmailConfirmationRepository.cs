using UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;

namespace UsersService.Core.Repositories;

public interface IEmailConfirmationRepository : IRepository
{
    Task<EmailConfirmationDto?> GetAsync(string email);

    Task<EmailConfirmationDto> CreateAsync(string email, string code, DateTime codeGeneratedAt,
        DateTime createdAt, DateTime codeLastSentAt);

    Task<bool> UpdateAsync(string email, string code, DateTime codeGeneratedAt, DateTime codeLastSentAt);

    Task<bool> UpdateAsync(string email, string code, DateTime codeGeneratedAt, DateTime codeLastSentAt, int codeSentCount);

    Task MarkEmailAsInvalid(string email);

    Task DeleteAsync(string email);
}