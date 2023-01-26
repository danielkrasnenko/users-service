namespace UsersService.Core.Services.AppClock;

/// <summary>
/// Represents time of the application
/// </summary>
public interface IAppClock
{
    public DateTime CurrentTimestamp { get; }
}