namespace UsersService.Infrastructure.AppSettings;

public class CodeConfirmationSettings
{
    public const string CodeConfirmation = "CodeConfirmation";

    public int CodeLifeTimeInSeconds { get; set; } = 5;

    public int ShortIntervalInSecondsForResending { get; set; } = 1;

    public int ShortIntervalGenerationsLimit { get; set; } = 5;

    public int LongIntervalInHoursForResending { get; set; } = 24;
}