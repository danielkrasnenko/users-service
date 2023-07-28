using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using SharedKernel.Utils.Extensions;
using UsersService.Core.Repositories;
using UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;
using UsersService.Domain.Entities;
using Z.EntityFramework.Plus;

namespace UsersService.Infrastructure.Persistence.Repositories;

public class PhoneNumberConfirmationRepository : RepositoryBase, IPhoneNumberConfirmationRepository
{
    private readonly IMapper _mapper;
    
    public PhoneNumberConfirmationRepository(AppDbContext context, IMapper mapper) : base(context)
    {
        _mapper = mapper;
    }

    public Task<PhoneNumberConfirmationDto?> GetAsync(string phoneNumber)
    {
        return Context.PhoneNumberConfirmations
            .Where(c => c.PhoneNumber == phoneNumber.FormatPhoneNumberForDb())
            .ProjectTo<PhoneNumberConfirmationDto>(_mapper.ConfigurationProvider)
            .SingleOrDefaultAsync();
    }

    public async Task<PhoneNumberConfirmationDto> CreateAsync(string phoneNumber, string code, DateTime codeGeneratedAt,
        DateTime createdAt, DateTime codeLastSentAt)
    {
        var confirmation = new PhoneNumberConfirmation
        {
            PhoneNumber = phoneNumber.FormatPhoneNumberForDb(),
            Code = code,
            CodeGeneratedAt = codeGeneratedAt,
            CodeLastSentAt = codeLastSentAt,
            CreatedAt = createdAt
        };

        Context.PhoneNumberConfirmations.Add(confirmation);

        await Context.SaveChangesAsync();

        return _mapper.Map<PhoneNumberConfirmationDto>(confirmation);
    }

    public async Task<bool> UpdateAsync(string phoneNumber, string code, DateTime codeGeneratedAt, DateTime codeLastSentAt)
    {
        return await Context.PhoneNumberConfirmations
            .Where(c => c.PhoneNumber == phoneNumber.FormatPhoneNumberForDb())
            .UpdateAsync(c => new PhoneNumberConfirmation
            {
                Code = code,
                CodeGeneratedAt = codeGeneratedAt,
                CodeLastSentAt = codeLastSentAt,
                CodeSentCount = c.CodeSentCount + 1
            }) > 0;
    }

    public async Task<bool> UpdateAsync(string phoneNumber, string code, DateTime codeGeneratedAt, DateTime codeLastSentAt,
        int codeSentCount)
    {
        return await Context.PhoneNumberConfirmations
            .Where(c => c.PhoneNumber == phoneNumber.FormatPhoneNumberForDb())
            .UpdateAsync(c => new PhoneNumberConfirmation
            {
                Code = code,
                CodeGeneratedAt = codeGeneratedAt,
                CodeLastSentAt = codeLastSentAt,
                CodeSentCount = codeSentCount
            }) > 0;
    }

    public Task MarkPhoneNumberAsInvalid(string phoneNumber)
    {
        return Context.PhoneNumberConfirmations
            .Where(c => c.PhoneNumber == phoneNumber.FormatPhoneNumberForDb())
            .UpdateAsync(c => new PhoneNumberConfirmation { PhoneNumberValid = false });
    }

    public Task DeleteAsync(string phoneNumber)
    {
        return Context.PhoneNumberConfirmations
            .Where(c => c.PhoneNumber == phoneNumber.FormatPhoneNumberForDb())
            .DeleteAsync();
    }
}