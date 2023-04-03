using MediatR;
using UsersService.Core.Exceptions.Web;
using UsersService.Core.Helpers.UserHelper;
using UsersService.Core.Repositories;
using UsersService.Core.Resources.Users;
using UsersService.Core.Services.UserAccessor;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.AddInviter;

public class AddInviterCommandHandler : IRequestHandler<AddInviterCommand>
{
    private readonly IUserRepository _userRepository;

    private readonly IUserAccessor _userAccessor;

    private readonly IUserHelper _userHelper;

    public AddInviterCommandHandler(IUserRepository userRepository, IUserAccessor userAccessor, IUserHelper userHelper)
    {
        _userRepository = userRepository;
        _userAccessor = userAccessor;
        _userHelper = userHelper;
    }

    public async Task<Unit> Handle(AddInviterCommand request, CancellationToken cancellationToken)
    {
        await _userHelper.CheckUserStatusAsync();

        if (await _userRepository.HasInviter(_userAccessor.UserId))
        {
            throw new BadRequestException(UserResources.InviterIsSpecified);
        }

        if (!await _userRepository.Exists(request.InviterId))
        {
            throw new BadRequestException(UserResources.InviterWasNotFound);
        }

        await _userRepository.SetInviterAsync(_userAccessor.UserId, request.InviterId);
        return Unit.Value;
    }
}