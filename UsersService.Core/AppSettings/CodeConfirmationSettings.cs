namespace UsersService.Core.AppSettings;

public class CodeConfirmationSettings
{
    public const string CodeConfirmation = "CodeConfirmation";

    public int CodeLifeTimeInSeconds { get; set; } = 300;
}