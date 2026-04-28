namespace ClientCache.Services.Providers;

public sealed class CacheApiCacheProvider : ICacheProvider
{
    private const string CacheName = "benchmark-cache";
    private const string BaseUrl = "https://benchmark/cache/";

    private readonly JsInteropService _js;

    public CacheApiCacheProvider(JsInteropService js) => _js = js;

    public CacheMethod Method => CacheMethod.CacheApi;

    public async Task<double> WriteAsync(string key, string value) =>
        await _js.CacheApiWriteAsync(CacheName, BaseUrl + key, value);

    public async Task<(string? Value, double ElapsedMs)> ReadAsync(string key)
    {
        ReadResult result = await _js.CacheApiReadAsync(CacheName, BaseUrl + key);
        return (result.Value, result.ElapsedMs);
    }

    public async Task RemoveAsync(string key) => await _js.CacheApiRemoveAsync(CacheName, BaseUrl + key);
    public async Task ClearAsync() => await _js.CacheApiClearAsync(CacheName);
}