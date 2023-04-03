using MediatR;
using UsersService.Core.Exceptions.Web;
using UsersService.Core.Helpers.UserHelper;
using UsersService.Core.Repositories;
using UsersService.Core.Resources.Users;
using UsersService.Core.Services.UserAccessor;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.UnblockUser;

public class UnblockUserCommandHandler : IRequestHandler<UnblockUserCommand>
{
    private readonly IUserBlockRepository _userBlockRepository;

    private readonly IUserAccessor _userAccessor;
    
    private readonly IUserHelper _userHelper;

    public UnblockUserCommandHandler(IUserBlockRepository userBlockRepository,
        IUserAccessor userAccessor, IUserHelper userHelper)
    {
        _userBlockRepository = userBlockRepository;
        _userAccessor = userAccessor;
        _userHelper = userHelper;
    }

    public async Task<Unit> Handle(UnblockUserCommand request, CancellationToken cancellationToken)
    {
        await _userHelper.CheckUserStatusAsync();

        ValidateUserForUnblocking(request.BlockedUserId);
        
        await _userBlockRepository.DeleteAsync(_userAccessor.UserId, request.BlockedUserId);
        
        return Unit.Value;
    }
    
    private void ValidateUserForUnblocking(Guid blockedUserId)
    {
        if (_userAccessor.UserId == blockedUserId)
        {
            throw new BadRequestException(UserResources.DataIsInvalid);
        }
    }
}