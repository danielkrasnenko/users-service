using MediatR;
using UsersService.Core.Exceptions.Web;
using UsersService.Core.Helpers.CodeConfirmationHelper;
using UsersService.Core.Helpers.UserHelper;
using UsersService.Core.Repositories;
using UsersService.Core.Resources.Users;
using UsersService.Core.Services.UserAccessor;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.ChangeEmail;

public class ChangeEmailCommandHandler : IRequestHandler<ChangeEmailCommand>
{
    private readonly IUserRepository _userRepository;

    private readonly IEmailConfirmationRepository _emailConfirmationRepository;
    
    private readonly IUserAccessor _userAccessor;
    
    private readonly IUserHelper _userHelper;

    private readonly ICodeConfirmationHelper _codeConfirmationHelper;

    public ChangeEmailCommandHandler(IUserRepository userRepository,
        IEmailConfirmationRepository emailConfirmationRepository, IUserAccessor userAccessor,
        IUserHelper userHelper, ICodeConfirmationHelper codeConfirmationHelper)
    {
        _userRepository = userRepository;
        _emailConfirmationRepository = emailConfirmationRepository;
        _userAccessor = userAccessor;
        _userHelper = userHelper;
        _codeConfirmationHelper = codeConfirmationHelper;
    }

    public async Task<Unit> Handle(ChangeEmailCommand request, CancellationToken cancellationToken)
    {
        await _userHelper.CheckUserStatusAsync();
        
        var confirmation = await _emailConfirmationRepository.GetAsync(request.NewEmail);

        if (!_codeConfirmationHelper.ValidateCodeConfirmation(confirmation, request.ConfirmationCode,
                out var errorMessage))
        {
            throw new BadRequestException(errorMessage);
        }

        await CheckEmailIsNotTakenAsync(request.NewEmail);

        await _userRepository.ChangeEmailAsync(_userAccessor.UserId, request.NewEmail, confirmation!);
        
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