using System.Text.Json.Serialization;
using MediatR;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.ReportUser;

public class ReportUserCommand : IRequest
{
    [JsonIgnore]
    public Guid UserForReportingId { get; set; }

    public string Reason { get; set; } = string.Empty;
}