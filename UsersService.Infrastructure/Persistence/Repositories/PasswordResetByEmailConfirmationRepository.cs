using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using UsersService.Core.Repositories;
using UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;
using UsersService.Domain.Entities;
using Z.EntityFramework.Plus;

namespace UsersService.Infrastructure.Persistence.Repositories;

public class PasswordResetByEmailConfirmationRepository : RepositoryBase, IPasswordResetByEmailConfirmationRepository
{
    private readonly IMapper _mapper;

    public PasswordResetByEmailConfirmationRepository(AppDbContext context, IMapper mapper) : base(context)
    {
        _mapper = mapper;
    }

    public Task<PasswordResetByEmailConfirmationDto?> GetByEmailAsync(string email)
    {
        return Context.PasswordResetByEmailConfirmations
            .Where(c => c.Email == email)
            .ProjectTo<PasswordResetByEmailConfirmationDto>(_mapper.ConfigurationProvider)
            .SingleOrDefaultAsync();
    }

    public async Task<PasswordResetByEmailConfirmationDto> CreateByEmailAsync(string email, string code, DateTime codeGeneratedAt)
    {
        var confirmation = new PasswordResetByEmailConfirmation
        {
            Email = email,
            Code = code,
            CodeGeneratedAt = codeGeneratedAt
        };

        await Context.SaveChangesAsync();

        return _mapper.Map<PasswordResetByEmailConfirmationDto>(confirmation);
    }
    
    public async Task<bool> UpdateByEmailAsync(string email, string code, DateTime codeGeneratedAt)
    {
        return await Context.PasswordResetByEmailConfirmations
            .Where(c => c.Email == email)
            .UpdateAsync(c => new PasswordResetByEmailConfirmation { Code = code, CodeGeneratedAt = codeGeneratedAt }) > 0;
    }
    
    public Task DeleteByEmailAsync(string email)
    {
        return Context.PasswordResetByEmailConfirmations.Where(c => c.Email == email).DeleteAsync();
    }
}