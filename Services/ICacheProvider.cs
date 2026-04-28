namespace ClientCache.Services;

public interface ICacheProvider
{
    CacheMethod Method { get; }
    Task<double> WriteAsync(string key, string value);
    Task<(string? Value, double ElapsedMs)> ReadAsync(string key);
    Task RemoveAsync(string key);
    Task ClearAsync();
}