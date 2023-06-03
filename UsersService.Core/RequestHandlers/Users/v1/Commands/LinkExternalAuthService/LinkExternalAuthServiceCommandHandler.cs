using MediatR;
using SharedKernel.Services.UserAccessor;
using SharedKernel.Utils.Extensions;
using UsersService.Core.Exceptions.Web;
using UsersService.Core.Helpers.UserHelper;
using UsersService.Core.Repositories;
using UsersService.Core.Resources.Users;
using UsersService.Core.Services.ExternalAuthServicesManager;
using UsersService.Domain.Enums;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.LinkExternalAuthService;

public class LinkExternalAuthServiceCommandHandler : IRequestHandler<LinkExternalAuthServiceCommand>
{
    private readonly IUserRepository _userRepository;

    private readonly IExternalAuthServicesManager _externalAuthServicesManager;

    private readonly IUserAccessor _userAccessor;
    
    private readonly IUserHelper _userHelper;

    public LinkExternalAuthServiceCommandHandler(
        IUserRepository userRepository,
        IExternalAuthServicesManager externalAuthServicesManager,
        IUserAccessor userAccessor,
        IUserHelper userHelper)
    {
        _userRepository = userRepository;
        _externalAuthServicesManager = externalAuthServicesManager;
        _userAccessor = userAccessor;
        _userHelper = userHelper;
    }

    public async Task<Unit> Handle(LinkExternalAuthServiceCommand request, CancellationToken cancellationToken)
    {
        await _userHelper.CheckUserStatusAsync();

        var login = await _userRepository.GetLoginAsync(_userAccessor.UserId, request.ExternalAuthService);

        if (login is not null)
        {
            return Unit.Value;
        }

        var userInfo = await _externalAuthServicesManager.GetUserInfoAsync(request.ExternalAuthService, request.AuthorizationCode);

        await CheckExternalLoginIsNotUsed(request.ExternalAuthService, userInfo.Id);
            
        await _externalAuthServicesManager.LinkAsync(_userAccessor.UserId, request.ExternalAuthService, userInfo);

        return Unit.Value;
    }

    private async Task CheckExternalLoginIsNotUsed(ExternalAuthService externalAuthService, string providerKey)
    {
        var userId = await _userRepository.GetUserIdByLoginAsync(externalAuthService, providerKey);

        if (userId.HasValue)
        {
            throw new BadRequestException(UserResources.ExternalAuthServiceLoginIsAlreadyUsed);
        }
    }
}