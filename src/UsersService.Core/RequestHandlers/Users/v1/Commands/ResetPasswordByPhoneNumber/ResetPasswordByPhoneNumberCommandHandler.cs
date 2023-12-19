using MediatR;
using Microsoft.AspNetCore.Http;
using SharedKernel.Exceptions.Web;
using UsersService.Core.Helpers.ResetPasswordCommandHelper;
using UsersService.Core.Repositories;
using UsersService.Core.RequestHandlers.Users.v1.Commands.CreateAuthTokens;
using UsersService.Core.RequestHandlers.Users.v1.Common.Responses;
using UsersService.Core.Resources.Users;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.ResetPasswordByPhoneNumber;

public class ResetPasswordByPhoneNumberCommandHandler : IRequestHandler<ResetPasswordByPhoneNumberCommand, AuthenticationDataResponse>
{
    private readonly IRepository _repository;

    private readonly IUserRepository _userRepository;

    private readonly IPhoneNumberConfirmationRepository _phoneNumberConfirmationRepository;

    private readonly IResetPasswordCommandHelper _resetPasswordCommandHelper;

    private readonly IMediator _mediator;

    private readonly IHttpContextAccessor _httpContextAccessor;

    public ResetPasswordByPhoneNumberCommandHandler(
        IRepository repository,
        IUserRepository userRepository,
        IPhoneNumberConfirmationRepository phoneNumberConfirmationRepository,
        IResetPasswordCommandHelper resetPasswordCommandHelper,
        IMediator mediator,
        IHttpContextAccessor httpContextAccessor)
    {
        _repository = repository;
        _userRepository = userRepository;
        _phoneNumberConfirmationRepository = phoneNumberConfirmationRepository;
        _resetPasswordCommandHelper = resetPasswordCommandHelper;
        _mediator = mediator;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<AuthenticationDataResponse> Handle(ResetPasswordByPhoneNumberCommand request, CancellationToken cancellationToken)
    {
        var confirmation = await _phoneNumberConfirmationRepository.GetAsync(request.PhoneNumber);

        if (!ResetPasswordCommandHelper.ValidateConfirmationCode(confirmation, request.ConfirmationCode,
                out var errorMessage))
        {
            throw new BadRequestException(errorMessage);
        }

        await CheckPhoneNumberIsConfirmedAsync(request.PhoneNumber);

        var userId = await _userRepository.GetUserIdByConfirmedPhoneNumberAsync(request.PhoneNumber);

        await _repository.BeginTransactionAsync();

        await _resetPasswordCommandHelper.ResetPasswordAsync(userId, request.NewPassword);

        var response = await _mediator.Send(new CreateAuthTokensCommand
            {
                UserId = userId,
                DeviceId = request.DeviceId,
                DeviceName = request.DeviceName,
                IpAddress = _httpContextAccessor.HttpContext?.Connection.RemoteIpAddress
            },
            cancellationToken);

        await _repository.CommitTransactionAsync();

        return response;
    }

    private async Task CheckPhoneNumberIsConfirmedAsync(string phoneNumber)
    {
        if (!await _userRepository.CheckIfPhoneNumberIsTaken(phoneNumber))
        {
            throw new BadRequestException(UserResources.PhoneNumberIsNotConfirmed);
        }
    }
}