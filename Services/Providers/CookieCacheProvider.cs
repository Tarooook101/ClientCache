namespace ClientCache.Services.Providers;

public sealed class CookieCacheProvider : ICacheProvider
{
    private readonly JsInteropService _js;

    public CookieCacheProvider(JsInteropService js) => _js = js;

    public CacheMethod Method => CacheMethod.CookieStorage;

    public async Task<double> WriteAsync(string key, string value) =>
        await _js.CookieWriteAsync(key, value, 1);

    public async Task<(string? Value, double ElapsedMs)> ReadAsync(string key)
    {
        ReadResult result = await _js.CookieReadAsync(key);
        return (result.Value, result.ElapsedMs);
    }

    public async Task RemoveAsync(string key) => await _js.CookieRemoveAsync(key);
    public async Task ClearAsync() => await _js.CookieClearAsync();
}