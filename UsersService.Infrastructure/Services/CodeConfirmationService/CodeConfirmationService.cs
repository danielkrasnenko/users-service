using Microsoft.Extensions.Options;
using UsersService.Core.Services.AppClock;
using UsersService.Core.Services.CodeConfirmationService;
using UsersService.Infrastructure.AppSettings;

namespace UsersService.Infrastructure.Services.CodeConfirmationService;

public class CodeConfirmationService : ICodeConfirmationService
{
    private readonly Random _random = new();

    private readonly IAppClock _appClock;

    private readonly CodeConfirmationSettings _codeConfirmationSettings;

    public CodeConfirmationService(IAppClock appClock, IOptions<CodeConfirmationSettings> codeConfirmationSettings)
    {
        _appClock = appClock;
        _codeConfirmationSettings = codeConfirmationSettings.Value;
    }

    public bool TryGenerate(DateTime? lastGeneratedAt, out string code, out DateTime codeGeneratedAt)
    {
        if (lastGeneratedAt.HasValue && (_appClock.CurrentTimestamp - lastGeneratedAt.Value).Seconds <
            _codeConfirmationSettings.ShortIntervalInSecondsForResending)
        {
            code = "";
            codeGeneratedAt = DateTime.MinValue;
            return false;
        }

        code = _random.Next(0, 1000000).ToString("D6");
        codeGeneratedAt = _appClock.CurrentTimestamp;
        return true;
    }
    
    public (CodeGenerationResult result, int? timeTillNextGeneration) TryGenerate(DateTime? lastGeneratedAt, int codeGenerationsCount, out string code, out DateTime codeGeneratedAt)
    {
        if (lastGeneratedAt.HasValue)
        {
            var timestamp = _appClock.CurrentTimestamp;
            if (codeGenerationsCount <= _codeConfirmationSettings.ShortIntervalGenerationsLimit)
            {
                if ((timestamp - lastGeneratedAt.Value).Seconds <
                    _codeConfirmationSettings.ShortIntervalInSecondsForResending)
                {
                    code = "";
                    codeGeneratedAt = DateTime.MinValue;
                    return (CodeGenerationResult.ShortIntervalExceeded, (lastGeneratedAt.Value.AddSeconds(_codeConfirmationSettings.ShortIntervalInSecondsForResending) - timestamp).Seconds);
                }
            }
            else
            {
                if ((timestamp - lastGeneratedAt.Value).Hours <
                    _codeConfirmationSettings.LongIntervalInHoursForResending)
                {
                    code = "";
                    codeGeneratedAt = DateTime.MinValue;
                    return (CodeGenerationResult.LongIntervalExceeded, (lastGeneratedAt.Value.AddHours(_codeConfirmationSettings.LongIntervalInHoursForResending) - timestamp).Hours);
                }
            }
        }
        
        code = _random.Next(0, 1000000).ToString("D6");
        codeGeneratedAt = _appClock.CurrentTimestamp;
        return (CodeGenerationResult.Ok, null);
    }
    
    public bool IsExpired(DateTime generatedAt)
    {
        return (_appClock.CurrentTimestamp - generatedAt).Seconds > _codeConfirmationSettings.CodeLifeTimeInSeconds;
    }
}