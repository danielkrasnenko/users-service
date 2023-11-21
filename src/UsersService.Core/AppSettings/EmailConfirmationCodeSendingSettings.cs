namespace UsersService.Core.AppSettings;

public class EmailConfirmationCodeSendingSettings
{
    public const string EmailConfirmationCodeSending = "EmailConfirmationCodeSending";

    /// <summary>
    /// How many times confirmation code can be sent during extendable long interval
    /// </summary>
    public int IntervalSendingLimit { get; set; } = 5;

    /// <summary>
    /// Long interval for counting number of sent codes
    /// </summary>
    /// <remarks>Used if the last time code was sent is within that interval</remarks>
    public int LimitIntervalInHours { get; set; } = 24;

    /// <summary>
    /// Required minimum interval for resending codes 
    /// </summary>
    public int ShortIntervalInSecondsForResending { get; set; } = 60;
}