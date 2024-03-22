using System.Text.Json.Serialization;
using MediatR;
using SharedKernel.Attributes;
using SharedKernel.Enums;
using SharedKernel.JsonConverters;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.UpdateUser;

public class UpdateUserCommand : IRequest
{
    public string Name { get; set; } = string.Empty;

    [JsonConverter(typeof(EnumAttributeNameConverter<AppLanguage, IsoNameAttribute>))]
    public AppLanguage AppLanguage { get; set; }
}