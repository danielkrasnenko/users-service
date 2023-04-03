namespace UsersService.Core.Services.CodeConfirmationService;

public enum CodeGenerationResult
{
    Ok = 1,
    
    ShortIntervalExceeded = 2,
    
    LongIntervalExceeded = 3
}