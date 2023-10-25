using MediatR;
using Microsoft.AspNetCore.Http;
using SharedKernel.Exceptions.Web;
using SharedKernel.Services.AppClock;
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

    private readonly IHttpContextAccessor _httpContextAccessor;
    
    public LoginUserViaExternalServiceCommandHandler(IRepository repository, IUserRepository userRepository,
        IExternalAuthServicesManager externalAuthServicesManager, IMediator mediator, IAppClock appClock,
        IHttpContextAccessor httpContextAccessor)
    {
        _repository = repository;
        _userRepository = userRepository;
        _externalAuthServicesManager = externalAuthServicesManager;
        _mediator = mediator;
        _appClock = appClock;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<AuthenticationDataResponse> Handle(LoginUserViaExternalServiceCommand request, CancellationToken cancellationToken)
    {
        var userInfo = await _externalAuthServicesManager.GetUserInfoAsync(
            request.ExternalAuthService, request.AuthorizationCode);

        var userIdFromLogin = await _userRepository.GetUserIdByLoginAsync(request.ExternalAuthService, userInfo.Id);

        if (!userIdFromLogin.HasValue)
        {
            throw new BadRequestException(UserResources.UserWasNotFound);
        }

        await _repository.BeginTransactionAsync();

        await _userRepository.UpdateAsync(userIdFromLogin.Value, _appClock.CurrentTimestamp);

        var response = await CreateTokensAsync(userIdFromLogin.Value, request, cancellationToken);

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
            IpAddress = _httpContextAccessor.HttpContext?.Connection.RemoteIpAddress
        }, cancellationToken);
    }
}