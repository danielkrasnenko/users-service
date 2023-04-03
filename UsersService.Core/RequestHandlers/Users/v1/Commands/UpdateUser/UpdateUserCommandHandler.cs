using MediatR;
using UsersService.Core.Exceptions.Web;
using UsersService.Core.Helpers.UserHelper;
using UsersService.Core.Repositories;
using UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;
using UsersService.Core.Resources.Users;
using UsersService.Core.Services.UserAccessor;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.UpdateUser;

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, UserDto>
{
    private readonly IUserRepository _userRepository;

    private readonly IUserAccessor _userAccessor;

    private readonly IUserHelper _userHelper;

    public UpdateUserCommandHandler(IUserRepository userRepository,
        IUserAccessor userAccessor, IUserHelper userHelper)
    {
        _userRepository = userRepository;
        _userAccessor = userAccessor;
        _userHelper = userHelper;
    }

    public async Task<UserDto> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        await _userHelper.CheckUserStatusAsync();

        var response = await _userRepository.UpdateAsync(_userAccessor.UserId, request);

        if (response is null)
        {
            throw new BadRequestException(UserResources.UserWasNotFound);
        }

        return response;
    }
}