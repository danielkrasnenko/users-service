namespace UsersService.Core.AppSettings;

public class EmailConfirmationCodeSendingSettings
{
    public const string EmailConfirmationCodeSending = "EmailConfirmationCodeSending";

    public int IntervalSendingLimit { get; set; } = 5;

    public int LimitIntervalInHours { get; set; } = 24;

    public int ShortIntervalInSecondsForResending { get; set; } = 60;
}