using MediatR;
using UsersService.Core.Exceptions.Web;
using UsersService.Core.Helpers.ResetPasswordCommandHelper;
using UsersService.Core.Repositories;
using UsersService.Core.Resources.Users;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.ResetPasswordByPhoneNumber;

public class ResetPasswordByPhoneNumberCommandHandler : IRequestHandler<ResetPasswordByPhoneNumberCommand>
{
    private readonly IUserRepository _userRepository;

    private readonly IPhoneNumberConfirmationRepository _phoneNumberConfirmationRepository;

    private readonly IResetPasswordCommandHelper _resetPasswordCommandHelper;

    public ResetPasswordByPhoneNumberCommandHandler(
        IUserRepository userRepository,
        IPhoneNumberConfirmationRepository phoneNumberConfirmationRepository,
        IResetPasswordCommandHelper resetPasswordCommandHelper)
    {
        _userRepository = userRepository;
        _phoneNumberConfirmationRepository = phoneNumberConfirmationRepository;
        _resetPasswordCommandHelper = resetPasswordCommandHelper;
    }

    public async Task<Unit> Handle(ResetPasswordByPhoneNumberCommand request, CancellationToken cancellationToken)
    {
        var confirmation = await _phoneNumberConfirmationRepository.GetAsync(request.PhoneNumber);

        if (!ResetPasswordCommandHelper.ValidateConfirmationCode(confirmation, request.ConfirmationCode,
                out var errorMessage))
        {
            throw new BadRequestException(errorMessage);
        }

        await CheckPhoneNumberIsConfirmedAsync(request.PhoneNumber);

        var userId = await _userRepository.GetUserIdByConfirmedPhoneNumberAsync(request.PhoneNumber);

        await _resetPasswordCommandHelper.ResetPasswordAsync(userId, request.NewPassword);

        return Unit.Value;
    }

    private async Task CheckPhoneNumberIsConfirmedAsync(string phoneNumber)
    {
        if (!await _userRepository.CheckIfPhoneNumberIsTaken(phoneNumber))
        {
            throw new BadRequestException(UserResources.PhoneNumberIsNotConfirmed);
        }
    }
}