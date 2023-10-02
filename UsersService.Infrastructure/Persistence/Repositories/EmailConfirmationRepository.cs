using Microsoft.EntityFrameworkCore;
using UsersService.Core.Repositories;
using UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;
using UsersService.Domain.Entities;
using Z.EntityFramework.Plus;

namespace UsersService.Infrastructure.Persistence.Repositories;

public class EmailConfirmationRepository : RepositoryBase, IEmailConfirmationRepository
{
    public EmailConfirmationRepository(AppDbContext context) : base(context)
    {
    }

    public Task<EmailConfirmationDto?> GetAsync(string email)
    {
        return Context.EmailConfirmations
            .Where(c => c.Email == email)
            .Select(c => new EmailConfirmationDto
            {
                Email = c.Email,
                EmailValid = c.EmailValid,
                Code = c.Code,
                CodeSentCount = c.CodeSentCount,
                CodeLastSentAt = c.CodeLastSentAt,
                CodeGeneratedAt = c.CodeGeneratedAt
            })
            .SingleOrDefaultAsync();
    }

    public async Task<EmailConfirmationDto> CreateAsync(string email, string code, DateTime codeGeneratedAt,
        DateTime createdAt, DateTime codeLastSentAt)
    {
        var confirmation = new EmailConfirmation
        {
            Email = email,
            Code = code,
            CodeGeneratedAt = codeGeneratedAt,
            CodeLastSentAt = codeLastSentAt,
            CreatedAt = createdAt
        };

        Context.EmailConfirmations.Add(confirmation);

        await Context.SaveChangesAsync();

        return new EmailConfirmationDto
        {
            Email = confirmation.Email,
            EmailValid = confirmation.EmailValid,
            Code = confirmation.Code,
            CodeSentCount = confirmation.CodeSentCount,
            CodeLastSentAt = confirmation.CodeLastSentAt,
            CodeGeneratedAt = confirmation.CodeGeneratedAt
        };
    }

    public async Task<bool> UpdateAsync(string email, string code, DateTime codeGeneratedAt, DateTime codeLastSentAt)
    {
        return await Context.EmailConfirmations
                   .Where(c => c.Email == email)
                   .UpdateAsync(c => new EmailConfirmation
                   {
                       Code = code,
                       CodeLastSentAt = codeLastSentAt,
                       CodeGeneratedAt = codeGeneratedAt,
                       CodeSentCount = c.CodeSentCount + 1
                   }) == 1;
    }

    public async Task<bool> UpdateAsync(string email, string code, DateTime codeGeneratedAt, DateTime codeLastSentAt,
        int codeSentCount)
    {
        return await Context.EmailConfirmations
            .Where(c => c.Email == email)
            .UpdateAsync(c => new EmailConfirmation
            {
                Code = code,
                CodeLastSentAt = codeLastSentAt,
                CodeGeneratedAt = codeGeneratedAt,
                CodeSentCount = codeSentCount
            }) == 1;
    }

    public Task MarkEmailAsInvalid(string email)
    {
        return Context.EmailConfirmations
            .Where(c => c.Email == email)
            .UpdateAsync(c => new EmailConfirmation { EmailValid = false });
    }

    public Task DeleteAsync(string email)
    {
        return Context.EmailConfirmations.Where(c => c.Email == email).DeleteAsync();
    }
}