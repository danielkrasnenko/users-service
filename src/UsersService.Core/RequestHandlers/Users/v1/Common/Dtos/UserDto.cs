using SharedKernel.Enums;

namespace UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;

public class UserDto
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public string Email { get; set; } = null!;

    public bool EmailConfirmed { get; set; }

    public string PhoneNumber { get; set; } = null!;

    public bool PhoneNumberConfirmed { get; set; }

    public UserStatus Status { get; set; }

    public AppLanguage AppLanguage { get; set; }

    public DateTime RegisteredAt { get; set; }

    public Guid? InviterId { get; set; }

    public List<string> Roles { get; set; } = null!;
}