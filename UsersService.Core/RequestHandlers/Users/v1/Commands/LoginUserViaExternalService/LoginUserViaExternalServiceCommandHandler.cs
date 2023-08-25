using MediatR;
using SharedKernel.Services.AppClock;
using SharedKernel.Utils.Extensions;
using UsersService.Core.Exceptions.Web;
using UsersService.Core.Repositories;
using UsersService.Core.RequestHandlers.Users.v1.Commands.CreateAuthTokens;
using UsersService.Core.RequestHandlers.Users.v1.Common.Responses;
using UsersService.Core.Resources.Users;
using UsersService.Core.Utils.ExternalAuthServicesManager;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.LoginUserViaExternalService;

/// <summary>
/// Request handler for <see cref="LoginUserViaExternalServiceCommand"/>
/// </summary>
public class LoginUserViaExternalServiceCommandHandler : IRequestHandler<LoginUserViaExternalServiceCommand, AuthenticationDataResponse>
{
    private readonly IRepository _repository;

    private readonly IUserRepository _userRepository;
    
    private readonly IExternalAuthServicesManager _externalAuthServicesManager;

    private readonly IMediator _mediator;

    private readonly IAppClock _appClock;
    
    public LoginUserViaExternalServiceCommandHandler(IRepository repository, IUserRepository userRepository,
        IExternalAuthServicesManager externalAuthServicesManager, IMediator mediator, IAppClock appClock)
    {
        _repository = repository;
        _userRepository = userRepository;
        _externalAuthServicesManager = externalAuthServicesManager;
        _mediator = mediator;
        _appClock = appClock;
    }

    public async Task<AuthenticationDataResponse> Handle(LoginUserViaExternalServiceCommand request, CancellationToken cancellationToken)
    {
        var userInfo = await _externalAuthServicesManager.GetUserInfoAsync(
            request.ExternalAuthService, request.AuthorizationCode);

        var userIdFromLogin = await _userRepository.GetUserIdByLoginAsync(request.ExternalAuthService, userInfo.Id);

        if (userIdFromLogin.HasValue)
        {
            return await CreateTokensAsync(userIdFromLogin.Value, request, cancellationToken);
        }

        var userId = userInfo.Email is not null
            ? await _userRepository.GetUserIdByConfirmedEmailAsync(userInfo.Email.NormalizeForDb(false))
            : null;

        if (!userId.HasValue)
        {
            throw new BadRequestException(UserResources.UserWasNotFound);
        }

        await _externalAuthServicesManager.LinkAsync(userId.Value, request.ExternalAuthService, userInfo);

        await _repository.BeginTransactionAsync();

        await _userRepository.UpdateAsync(userId.Value, _appClock.CurrentTimestamp);

        var response = await CreateTokensAsync(userId.Value, request, cancellationToken);

        await _repository.CommitTransactionAsync();

        return response;
    }

    private Task<AuthenticationDataResponse> CreateTokensAsync(Guid userId, LoginUserViaExternalServiceCommand command, CancellationToken cancellationToken)
    {
        return _mediator.Send(new CreateAuthTokensCommand
        {
            UserId = userId,
            DeviceId = command.DeviceId,
            DeviceName = command.DeviceName,
            LocationName = command.LocationName,
            IpAddress = command.IpAddress,
        }, cancellationToken);
    }
}