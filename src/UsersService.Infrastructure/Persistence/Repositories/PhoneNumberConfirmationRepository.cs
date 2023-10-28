using Microsoft.EntityFrameworkCore;
using UsersService.Core.Repositories;
using UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;
using UsersService.Domain.Entities;

namespace UsersService.Infrastructure.Persistence.Repositories;

public class PhoneNumberConfirmationRepository : RepositoryBase, IPhoneNumberConfirmationRepository
{
    public PhoneNumberConfirmationRepository(AppDbContext context) : base(context)
    {
    }

    public Task<PhoneNumberConfirmationDto?> GetAsync(string phoneNumber)
    {
        return Context.PhoneNumberConfirmations
            .Where(c => c.PhoneNumber == phoneNumber)
            .Select(c => new PhoneNumberConfirmationDto
            {
                PhoneNumber = c.PhoneNumber,
                PhoneNumberValid = c.PhoneNumberValid,
                Code = c.Code,
                CodeSentCount = c.CodeSentCount,
                CodeLastSentAt = c.CodeLastSentAt,
                CodeGeneratedAt = c.CodeGeneratedAt
            })
            .SingleOrDefaultAsync();
    }

    public async Task<PhoneNumberConfirmationDto> CreateAsync(string phoneNumber, string code, DateTime codeGeneratedAt,
        DateTime createdAt, DateTime codeLastSentAt)
    {
        var confirmation = new PhoneNumberConfirmation
        {
            PhoneNumber = phoneNumber,
            Code = code,
            CodeGeneratedAt = codeGeneratedAt,
            CodeLastSentAt = codeLastSentAt,
            CreatedAt = createdAt
        };

        Context.PhoneNumberConfirmations.Add(confirmation);

        await Context.SaveChangesAsync();

        return new PhoneNumberConfirmationDto
        {
            PhoneNumber = confirmation.PhoneNumber,
            PhoneNumberValid = confirmation.PhoneNumberValid,
            Code = confirmation.Code,
            CodeSentCount = confirmation.CodeSentCount,
            CodeLastSentAt = confirmation.CodeLastSentAt,
            CodeGeneratedAt = confirmation.CodeGeneratedAt
        };
    }

    public async Task<bool> UpdateAsync(string phoneNumber, string code, DateTime codeGeneratedAt, DateTime codeLastSentAt)
    {
        return await Context.PhoneNumberConfirmations
            .Where(c => c.PhoneNumber == phoneNumber)
            .ExecuteUpdateAsync(calls => calls
                .SetProperty(c => c.Code, code)
                .SetProperty(c => c.CodeGeneratedAt, codeGeneratedAt)
                .SetProperty(c => c.CodeLastSentAt, codeLastSentAt)
                .SetProperty(c => c.CodeSentCount, c => c.CodeSentCount + 1)
            ) > 0;
    }

    public async Task<bool> UpdateAsync(string phoneNumber, string code, DateTime codeGeneratedAt, DateTime codeLastSentAt,
        int codeSentCount)
    {
        return await Context.PhoneNumberConfirmations
            .Where(c => c.PhoneNumber == phoneNumber)
            .ExecuteUpdateAsync(calls => calls
                .SetProperty(c => c.Code, code)
                .SetProperty(c => c.CodeGeneratedAt, codeGeneratedAt)
                .SetProperty(c => c.CodeLastSentAt, codeLastSentAt)
                .SetProperty(c => c.CodeSentCount, codeSentCount)
            ) > 0;
    }

    public Task MarkPhoneNumberAsInvalid(string phoneNumber)
    {
        return Context.PhoneNumberConfirmations
            .Where(c => c.PhoneNumber == phoneNumber)
            .ExecuteUpdateAsync(calls => calls
                .SetProperty(c => c.PhoneNumberValid, false)
            );
    }

    public Task DeleteAsync(string phoneNumber)
    {
        return Context.PhoneNumberConfirmations
            .Where(c => c.PhoneNumber == phoneNumber)
            .ExecuteDeleteAsync();
    }
}