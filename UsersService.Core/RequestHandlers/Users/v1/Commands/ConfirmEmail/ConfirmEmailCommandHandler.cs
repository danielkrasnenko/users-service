using MediatR;
using UsersService.Core.Exceptions.Web;
using UsersService.Core.Helpers.CodeConfirmationHelper;
using UsersService.Core.Helpers.UserHelper;
using UsersService.Core.Repositories;
using UsersService.Core.Resources.Users;
using UsersService.Core.Services.UserAccessor;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.ConfirmEmail;

public class ConfirmEmailCommandHandler : IRequestHandler<ConfirmEmailCommand>
{
    private readonly IUserRepository _userRepository;
    
    private readonly IEmailConfirmationRepository _emailConfirmationRepository;
    
    private readonly IUserAccessor _userAccessor;
    
    private readonly IUserHelper _userHelper;

    private readonly ICodeConfirmationHelper _codeConfirmationHelper;

    public ConfirmEmailCommandHandler(
        IUserRepository userRepository,
        IEmailConfirmationRepository emailConfirmationRepository,
        IUserAccessor userAccessor,
        IUserHelper userHelper,
        ICodeConfirmationHelper codeConfirmationHelper)
    {
        _userRepository = userRepository;
        _emailConfirmationRepository = emailConfirmationRepository;
        _userAccessor = userAccessor;
        _userHelper = userHelper;
        _codeConfirmationHelper = codeConfirmationHelper;
    }

    public async Task<Unit> Handle(ConfirmEmailCommand request, CancellationToken cancellationToken)
    {
        await _userHelper.CheckUserStatusAsync();

        var userEmail = await _userRepository.GetEmailAsync(_userAccessor.UserId);
        
        var confirmation = await _emailConfirmationRepository.GetAsync(userEmail);

        if (!_codeConfirmationHelper.ValidateCodeConfirmation(confirmation, request.ConfirmationCode,
                out var errorMessage))
        {
            throw new BadRequestException(errorMessage);
        }

        await CheckEmailIsNotTakenAsync(userEmail);

        await _userRepository.ConfirmEmailAsync(_userAccessor.UserId, confirmation!);
        
        return Unit.Value;
    }

    private async Task CheckEmailIsNotTakenAsync(string email)
    {
        if (await _userRepository.CheckIfEmailIsTakenAsync(email))
        {
            await _emailConfirmationRepository.DeleteAsync(email);
            
            throw new BadRequestException(UserResources.EmailIsTaken);
        }
    }
}