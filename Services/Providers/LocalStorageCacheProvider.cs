namespace ClientCache.Services.Providers;

public sealed class LocalStorageCacheProvider : ICacheProvider
{
    private readonly JsInteropService _js;

    public LocalStorageCacheProvider(JsInteropService js) => _js = js;

    public CacheMethod Method => CacheMethod.LocalStorage;

    public async Task<double> WriteAsync(string key, string value) =>
        await _js.LocalStorageWriteAsync(key, value);

    public async Task<(string? Value, double ElapsedMs)> ReadAsync(string key)
    {
        ReadResult result = await _js.LocalStorageReadAsync(key);
        return (result.Value, result.ElapsedMs);
    }

    public async Task RemoveAsync(string key) => await _js.LocalStorageRemoveAsync(key);
    public async Task ClearAsync() => await _js.LocalStorageClearAsync();
}