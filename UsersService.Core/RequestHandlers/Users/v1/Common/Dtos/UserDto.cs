using AutoMapper;
using SharedKernel.Enums;
using UsersService.Core.Mappings;
using UsersService.Domain.Entities;

namespace UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;

public class UserDto : IMapFrom<AppUser>
{
    public Guid Id { get; set; }
    
    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;
    
    public bool EmailConfirmed { get; set; }

    public string PhoneNumber { get; set; } = string.Empty;

    public bool PhoneNumberConfirmed { get; set; }

    public AppUserStatus Status { get; set; }

    public Language Language { get; set; }

    public DateTime RegisteredAt { get; set; }
    
    public Guid? InviterId { get; set; }

    public List<string> Roles { get; set; } = null!;
    
    public void Configure(Profile profile)
    {
        profile.CreateMap<AppUser, UserDto>()
            .ForMember(r => r.Roles, opt => opt.MapFrom(u => u.Roles.Select(r => r.Name)));
    }
}