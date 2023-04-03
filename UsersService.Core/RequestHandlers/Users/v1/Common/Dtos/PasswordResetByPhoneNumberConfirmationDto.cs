using UsersService.Core.Mappings;
using UsersService.Domain.Entities;
using UsersService.Domain.Interfaces;

namespace UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;

public class PasswordResetByPhoneNumberConfirmationDto : IMapFrom<PasswordResetByPhoneNumberConfirmation>, IConfirmation
{
    public long Id { get; set; }

    public string PhoneNumber { get; set; } = string.Empty;
    
    public string Code { get; set; } = string.Empty;
    
    public int CodeGenerationsCount { get; set; }

    public DateTime CodeGeneratedAt { get; set; }
}