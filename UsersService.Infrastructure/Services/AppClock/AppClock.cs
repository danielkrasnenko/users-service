using UsersService.Core.Services.AppClock;

namespace UsersService.Infrastructure.Services.AppClock;

/// <summary>
/// Concrete class that implements provides application time
/// </summary>
public class AppClock : IAppClock
{
    public DateTime CurrentTimestamp => DateTime.UtcNow;
}