using MediatR;
using UsersService.Core.Exceptions.Web;
using UsersService.Core.Helpers.UserHelper;
using UsersService.Core.Repositories;
using UsersService.Core.Resources.Users;
using UsersService.Core.Services.UserAccessor;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.BlockUser;

public class BlockUserCommandHandler : IRequestHandler<BlockUserCommand>
{
    private readonly IUserBlockRepository _userBlockRepository;

    private readonly IUserAccessor _userAccessor;
    
    private readonly IUserHelper _userHelper;

    public BlockUserCommandHandler(IUserBlockRepository userBlockRepository, IUserAccessor userAccessor, IUserHelper userHelper)
    {
        _userBlockRepository = userBlockRepository;
        _userAccessor = userAccessor;
        _userHelper = userHelper;
    }

    public async Task<Unit> Handle(BlockUserCommand request, CancellationToken cancellationToken)
    {
        await _userHelper.CheckUserStatusAsync();
        
        ValidateUserForBlocking(request.UserForBlockingId);
        
        if (!await _userBlockRepository.ExistsAsync(_userAccessor.UserId, request.UserForBlockingId))
        {
            await _userBlockRepository.CreateAsync(_userAccessor.UserId, request.UserForBlockingId);
        }

        return Unit.Value;
    }

    private void ValidateUserForBlocking(Guid userForBlockingId)
    {
        if (_userAccessor.UserId == userForBlockingId)
        {
            throw new BadRequestException(UserResources.DataIsInvalid);
        }
    }
}