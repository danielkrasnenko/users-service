using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using SharedKernel.Utils.Extensions;
using UsersService.Core.Repositories;
using UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;
using UsersService.Domain.Entities;
using Z.EntityFramework.Plus;

namespace UsersService.Infrastructure.Persistence.Repositories;

public class PasswordResetByPhoneNumberConfirmationRepository : RepositoryBase, IPasswordResetByPhoneNumberConfirmationRepository
{
    private readonly IMapper _mapper;

    public PasswordResetByPhoneNumberConfirmationRepository(AppDbContext context, IMapper mapper) : base(context)
    {
        _mapper = mapper;
    }
    
    public Task<PasswordResetByPhoneNumberConfirmationDto?> GetByPhoneNumberAsync(string phoneNumber)
    {
        return Context.PasswordResetByPhoneNumberConfirmations
            .Where(c => c.PhoneNumber == phoneNumber.FormatPhoneNumberForDb())
            .ProjectTo<PasswordResetByPhoneNumberConfirmationDto>(_mapper.ConfigurationProvider)
            .SingleOrDefaultAsync();
    }

    public async Task<PasswordResetByPhoneNumberConfirmationDto> CreateByPhoneNumberAsync(string phoneNumber, string code, DateTime codeGeneratedAt)
    {
        var confirmation = new PasswordResetByPhoneNumberConfirmation
        {
            PhoneNumber = phoneNumber.FormatPhoneNumberForDb(),
            Code = code,
            CodeGeneratedAt = codeGeneratedAt
        };

        await Context.SaveChangesAsync();

        return _mapper.Map<PasswordResetByPhoneNumberConfirmationDto>(confirmation);
    }
    
    public async Task<bool> UpdateByPhoneNumberAsync(string phoneNumber, string code, DateTime codeGeneratedAt)
    {
        return await Context.PasswordResetByPhoneNumberConfirmations
            .Where(c => c.PhoneNumber == phoneNumber.FormatPhoneNumberForDb())
            .UpdateAsync(c => new PasswordResetByPhoneNumberConfirmation
                { Code = code, CodeGeneratedAt = codeGeneratedAt }) > 0;
    }

    public Task DeleteByPhoneNumberAsync(string phoneNumber)
    {
        return Context.PasswordResetByPhoneNumberConfirmations
            .Where(c => c.PhoneNumber == phoneNumber.FormatPhoneNumberForDb())
            .DeleteAsync();
    }
}