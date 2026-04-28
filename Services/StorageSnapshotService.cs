namespace ClientCache.Services;

public sealed class StorageSnapshotService
{
    private const string IdbDbName = "BenchmarkDB";
    private const string IdbStoreName = "BenchmarkStore";
    private const string CacheName = "benchmark-cache";

    private readonly JsInteropService _js;

    public StorageSnapshotService(JsInteropService js) => _js = js;

    public async Task<Dictionary<string, string>> GetSnapshotAsync(
        CacheMethod method, string keyPrefix = "bench_")
    {
        Dictionary<string, string> raw = method switch
        {
            CacheMethod.LocalStorage => await _js.GetLocalStorageSnapshotAsync(keyPrefix),
            CacheMethod.SessionStorage => await _js.GetSessionStorageSnapshotAsync(keyPrefix),
            CacheMethod.IndexedDB => await _js.GetIndexedDbSnapshotAsync(IdbDbName, IdbStoreName),
            CacheMethod.CacheApi => await _js.GetCacheApiSnapshotAsync(CacheName),
            CacheMethod.CookieStorage => await _js.GetCookieSnapshotAsync(),
            CacheMethod.MemoryCache => new Dictionary<string, string>(),
            _ => new Dictionary<string, string>()
        };

        return raw.ToDictionary(
            kv => kv.Key,
            kv => kv.Value.Length > 80
                ? kv.Value[..80] + $"…  [{kv.Value.Length:N0} chars total]"
                : kv.Value);
    }
}