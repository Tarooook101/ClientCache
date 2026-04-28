namespace ClientCache.Services.Providers;

public sealed class IndexedDbCacheProvider : ICacheProvider
{
    private const string DbName = "BenchmarkDB";
    private const string StoreName = "BenchmarkStore";

    private readonly JsInteropService _js;

    public IndexedDbCacheProvider(JsInteropService js) => _js = js;

    public CacheMethod Method => CacheMethod.IndexedDB;

    public async Task<double> WriteAsync(string key, string value) =>
        await _js.IndexedDbWriteAsync(DbName, StoreName, key, value);

    public async Task<(string? Value, double ElapsedMs)> ReadAsync(string key)
    {
        ReadResult result = await _js.IndexedDbReadAsync(DbName, StoreName, key);
        return (result.Value, result.ElapsedMs);
    }

    public async Task RemoveAsync(string key) => await _js.IndexedDbRemoveAsync(DbName, StoreName, key);
    public async Task ClearAsync() => await _js.IndexedDbClearAsync(DbName, StoreName);
}