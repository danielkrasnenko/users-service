namespace UsersService.Core.Services.HttpService;

/// <summary>
/// Service for making HTTP requests
/// </summary>
public interface IHttpService
{
    Task<Stream> GetStreamAsync(string url);

    Task<TItem> GetAsync<TItem>(string url, IDictionary<string, string>? queryParams = null);

    Task<TItem> PostAsync<TItem>(string url, HttpContent content);

    void SetBearerToken(string token);
}