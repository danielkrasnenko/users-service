using UsersService.Core.Mappings;
using UsersService.Domain.Entities;
using UsersService.Domain.Interfaces;

namespace UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;

public class PasswordResetByEmailConfirmationDto : IMapFrom<PasswordResetByEmailConfirmation>, IConfirmation
{
    public long Id { get; set; }

    public string Email { get; set; } = string.Empty;

    public string Code { get; set; } = string.Empty;
    
    public int CodeGenerationsCount { get; set; } = 1;

    public DateTime CodeGeneratedAt { get; set; }
}