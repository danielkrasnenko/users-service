using MediatR;
using SharedKernel.Utils.Extensions;

namespace UsersService.Core.RequestHandlers.Users.v1.Queries.CheckEmail;

public class CheckEmailQuery : IRequest<CheckEmailResponse>
{
    private string _email = string.Empty;
    public string Email
    {
        get => _email;
        set => _email = value.NormalizeForDb(false);
    }
}