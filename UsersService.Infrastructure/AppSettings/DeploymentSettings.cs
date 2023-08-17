namespace UsersService.Infrastructure.AppSettings;

/// <summary>
/// Deployment settings
/// </summary>
public class DeploymentSettings
{
    public const string SectionName = "Deployment";

    public bool? UseHSTS { get; set; } = null;
    public bool? EnableDevelopersPage { get; set; } = null;
    public bool? EnableApiDocs { get; set; } = null;
}