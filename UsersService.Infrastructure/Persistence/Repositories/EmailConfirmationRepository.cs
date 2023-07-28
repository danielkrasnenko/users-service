using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using SharedKernel.Utils.Extensions;
using UsersService.Core.Repositories;
using UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;
using UsersService.Domain.Entities;
using Z.EntityFramework.Plus;

namespace UsersService.Infrastructure.Persistence.Repositories;

public class EmailConfirmationRepository : RepositoryBase, IEmailConfirmationRepository
{
    private readonly IMapper _mapper;
    
    public EmailConfirmationRepository(AppDbContext context, IMapper mapper) : base(context)
    {
        _mapper = mapper;
    }

    public Task<EmailConfirmationDto?> GetAsync(string email)
    {
        return Context.EmailConfirmations
            .Where(c => c.Email == email.NormalizeForDb(false))
            .ProjectTo<EmailConfirmationDto>(_mapper.ConfigurationProvider)
            .SingleOrDefaultAsync();
    }

    public async Task<EmailConfirmationDto> CreateAsync(string email, string code, DateTime codeGeneratedAt,
        DateTime createdAt, DateTime codeLastSentAt)
    {
        var confirmation = new EmailConfirmation
        {
            Email = email.NormalizeForDb(false),
            Code = code,
            CodeGeneratedAt = codeGeneratedAt,
            CodeLastSentAt = codeLastSentAt,
            CreatedAt = createdAt
        };

        await Context.SaveChangesAsync();

        return _mapper.Map<EmailConfirmationDto>(confirmation);
    }

    public async Task<bool> UpdateAsync(string email, string code, DateTime codeGeneratedAt, DateTime codeLastSentAt)
    {
        return await Context.EmailConfirmations
                   .Where(c => c.Email == email.NormalizeForDb(false))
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
            .Where(c => c.Email == email.NormalizeForDb(false))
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
            .Where(c => c.Email == email.NormalizeForDb(false))
            .UpdateAsync(c => new EmailConfirmation { EmailValid = false });
    }

    public Task DeleteAsync(string email)
    {
        return Context.EmailConfirmations.Where(c => c.Email == email.NormalizeForDb(false)).DeleteAsync();
    }
}