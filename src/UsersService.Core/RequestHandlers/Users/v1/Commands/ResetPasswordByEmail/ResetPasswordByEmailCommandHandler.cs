using MediatR;
using Microsoft.AspNetCore.Http;
using SharedKernel.Exceptions.Web;
using UsersService.Core.Helpers.ResetPasswordCommandHelper;
using UsersService.Core.Repositories;
using UsersService.Core.RequestHandlers.Users.v1.Commands.CreateAuthTokens;
using UsersService.Core.RequestHandlers.Users.v1.Common.Responses;
using UsersService.Core.Resources.Users;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.ResetPasswordByEmail;

public class ResetPasswordByEmailCommandHandler : IRequestHandler<ResetPasswordByEmailCommand, AuthenticationDataResponse>
{
    private readonly IRepository _repository;

    private readonly IUserRepository _userRepository;

    private readonly IEmailConfirmationRepository _emailConfirmationRepository;

    private readonly IResetPasswordCommandHelper _resetPasswordCommandHelper;

    private readonly IMediator _mediator;

    private readonly IHttpContextAccessor _httpContextAccessor;

    public ResetPasswordByEmailCommandHandler(
        IRepository repository,
        IUserRepository userRepository,
        IEmailConfirmationRepository emailConfirmationRepository,
        IResetPasswordCommandHelper resetPasswordCommandHelper,
        IMediator mediator,
        IHttpContextAccessor httpContextAccessor)
    {
        _repository = repository;
        _userRepository = userRepository;
        _emailConfirmationRepository = emailConfirmationRepository;
        _resetPasswordCommandHelper = resetPasswordCommandHelper;
        _mediator = mediator;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<AuthenticationDataResponse> Handle(ResetPasswordByEmailCommand request, CancellationToken cancellationToken)
    {
        var confirmation = await _emailConfirmationRepository.GetAsync(request.Email);

        if (!ResetPasswordCommandHelper.ValidateConfirmationCode(confirmation, request.ConfirmationCode,
                out var errorMessage))
        {
            throw new BadRequestException(errorMessage);
        }

        await CheckEmailIsConfirmedAsync(request.Email);

        var userId = await _userRepository.GetUserIdByConfirmedEmailAsync(request.Email);

        if (!userId.HasValue)
        {
            throw new BadRequestException(UserResources.EmailIsNotConfirmed);
        }

        await _repository.BeginTransactionAsync();

        await _resetPasswordCommandHelper.ResetPasswordAsync(userId.Value, request.NewPassword);

        var response = await _mediator.Send(new CreateAuthTokensCommand
            {
                UserId = userId.Value,
                DeviceId = request.DeviceId,
                DeviceName = request.DeviceName,
                IpAddress = _httpContextAccessor.HttpContext?.Connection.RemoteIpAddress
            },
            cancellationToken);

        await _repository.CommitTransactionAsync();

        return response;
    }

    private async Task CheckEmailIsConfirmedAsync(string email)
    {
        if (!await _userRepository.CheckIfEmailIsTakenAsync(email))
        {
            throw new BadRequestException(UserResources.EmailIsNotConfirmed);
        }
    }
}