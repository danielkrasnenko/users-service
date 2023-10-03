namespace UsersService.Core.AppSettings;

public class PhoneNumberConfirmationCodeSendingSettings
{
    public const string PhoneNumberConfirmationCodeSending = "PhoneNumberConfirmationCodeSending";

    public int IntervalSendingLimit { get; set; } = 5;

    public int LimitIntervalInHours { get; set; } = 24;

    public int ShortIntervalInSecondsForResending { get; set; } = 60;
}