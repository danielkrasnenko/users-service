using UsersService.Core.Repositories;
using UsersService.Core.Services.AppleAuthService;
using UsersService.Core.Services.ExternalAuthServicesManager;
using UsersService.Core.Services.FacebookAuthService;
using UsersService.Core.Services.GoogleAuthService;
using UsersService.Domain.Enums;

namespace UsersService.Infrastructure.Services.ExternalAuthServicesManager;

public class ExternalAuthServicesManager : IExternalAuthServicesManager
{
    private readonly IUserRepository _userRepository;
    
    private readonly IAppleAuthService _appleAuthService;
    
    private readonly IGoogleAuthService _googleAuthService;
    
    private readonly IFacebookAuthService _facebookAuthService;

    public ExternalAuthServicesManager(IUserRepository userRepository, IAppleAuthService appleAuthService,
        IGoogleAuthService googleAuthService, IFacebookAuthService facebookAuthService)
    {
        _userRepository = userRepository;
        _appleAuthService = appleAuthService;
        _googleAuthService = googleAuthService;
        _facebookAuthService = facebookAuthService;
    }
    
    public async Task<IExternalAuthServiceUserInfo> GetUserInfoAsync(ExternalAuthService externalAuthService, string authCode) => externalAuthService switch
    {
        ExternalAuthService.Apple => await _appleAuthService.GetUserInfoAsync(authCode),
        ExternalAuthService.Google => await _googleAuthService.GetUserInfoAsync(authCode),
        ExternalAuthService.Facebook => await _facebookAuthService.GetUserInfoAsync(authCode),
        _ => throw new ArgumentOutOfRangeException(nameof(externalAuthService))
    };

    public Task<IAppleUserInfo> GetAppleUserInfoAsync(string authCode)
    {
        return _appleAuthService.GetUserInfoAsync(authCode);
    }

    public Task<IGoogleUserInfo> GetGoogleUserInfoAsync(string authCode)
    {
        return _googleAuthService.GetUserInfoAsync(authCode);
    }

    public Task<IFacebookUserInfo> GetFacebookUserInfoAsync(string authCode)
    {
        return _facebookAuthService.GetUserInfoAsync(authCode);
    }

    public async Task LinkAsync(Guid userId, ExternalAuthService externalAuthService, string authCode)
    {
        var userInfo = await GetUserInfoAsync(externalAuthService, authCode);

        await _userRepository.AddLoginAsync(userId, externalAuthService, userInfo.Id);
    }

    public Task LinkAsync(Guid userId, ExternalAuthService externalAuthService, IExternalAuthServiceUserInfo userInfo)
    {
        return _userRepository.AddLoginAsync(userId, externalAuthService, userInfo.Id);
    }
    
    public Task<bool> UnlinkAsync(Guid userId, ExternalAuthService externalAuthService)
    {
        return _userRepository.RemoveLoginAsync(userId, externalAuthService);
    }
}