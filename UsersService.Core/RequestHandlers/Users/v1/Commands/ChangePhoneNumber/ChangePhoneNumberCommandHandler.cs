using MediatR;
using UsersService.Core.Exceptions.Web;
using UsersService.Core.Helpers.CodeConfirmationHelper;
using UsersService.Core.Helpers.UserHelper;
using UsersService.Core.Repositories;
using UsersService.Core.Resources.Users;
using UsersService.Core.Services.CodeConfirmationService;
using UsersService.Core.Services.UserAccessor;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.ChangePhoneNumber;

public class ChangePhoneNumberCommandHandler : IRequestHandler<ChangePhoneNumberCommand>
{
    private readonly IUserRepository _userRepository;
    
    private readonly IPhoneNumberConfirmationRepository _phoneNumberConfirmationRepository;

    private readonly IUserAccessor _userAccessor;
    
    private readonly IUserHelper _userHelper;

    private readonly ICodeConfirmationHelper _codeConfirmationHelper;
    
    public ChangePhoneNumberCommandHandler(IUserRepository userRepository, ICodeConfirmationService codeConfirmationService,
        IPhoneNumberConfirmationRepository phoneNumberConfirmationRepository, IUserAccessor userAccessor, IUserHelper userHelper, ICodeConfirmationHelper codeConfirmationHelper)
    {
        _userRepository = userRepository;
        _phoneNumberConfirmationRepository = phoneNumberConfirmationRepository;
        _userAccessor = userAccessor;
        _userHelper = userHelper;
        _codeConfirmationHelper = codeConfirmationHelper;
    }

    public async Task<Unit> Handle(ChangePhoneNumberCommand request, CancellationToken cancellationToken)
    {
        await _userHelper.CheckUserStatusAsync();

        var confirmation = await _phoneNumberConfirmationRepository.GetAsync(request.NewPhoneNumber);

        if (!_codeConfirmationHelper.ValidateCodeConfirmation(confirmation, request.ConfirmationCode, out var errorMessage))
        {
            throw new BadRequestException(errorMessage);
        }

        await CheckPhoneNumberIsNotTakenAsync(request.NewPhoneNumber);

        await _userRepository.ChangePhoneNumberAsync(_userAccessor.UserId, request.NewPhoneNumber, confirmation!);
        
        return Unit.Value;
    }
    
    private async Task CheckPhoneNumberIsNotTakenAsync(string phoneNumber)
    {
        if (await _userRepository.CheckIfPhoneNumberIsTaken(phoneNumber))
        {
            await _phoneNumberConfirmationRepository.DeleteAsync(phoneNumber);
            
            throw new BadRequestException(UserResources.PhoneNumberIsTaken);
        }
    }
}