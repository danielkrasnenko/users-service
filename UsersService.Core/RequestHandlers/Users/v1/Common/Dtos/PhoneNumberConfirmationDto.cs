using SharedKernel.Mappings;
using UsersService.Domain.Entities;
using UsersService.Domain.Interfaces;

namespace UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;

public class PhoneNumberConfirmationDto : IMapFrom<PhoneNumberConfirmation>, IConfirmation
{
    public string PhoneNumber { get; set; } = string.Empty;

    public bool PhoneNumberValid { get; set; }

    public string Code { get; set; } = string.Empty;

    public int CodeSentCount { get; set; }

    public DateTime CodeGeneratedAt { get; set; }

    public DateTime CodeLastSentAt { get; set; }
}