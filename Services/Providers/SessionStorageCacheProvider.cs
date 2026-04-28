namespace ClientCache.Services.Providers;

public sealed class SessionStorageCacheProvider : ICacheProvider
{
    private readonly JsInteropService _js;

    public SessionStorageCacheProvider(JsInteropService js) => _js = js;

    public CacheMethod Method => CacheMethod.SessionStorage;

    public async Task<double> WriteAsync(string key, string value) =>
        await _js.SessionStorageWriteAsync(key, value);

    public async Task<(string? Value, double ElapsedMs)> ReadAsync(string key)
    {
        ReadResult result = await _js.SessionStorageReadAsync(key);
        return (result.Value, result.ElapsedMs);
    }

    public async Task RemoveAsync(string key) => await _js.SessionStorageRemoveAsync(key);
    public async Task ClearAsync() => await _js.SessionStorageClearAsync();
}