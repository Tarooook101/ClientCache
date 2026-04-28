namespace ClientCache.Services;

public sealed class JsInteropService : IAsyncDisposable
{
    private readonly IJSRuntime _jsRuntime;
    private IJSObjectReference? _module;

    private const double QuotaSentinel = -1d;

    public JsInteropService(IJSRuntime jsRuntime) => _jsRuntime = jsRuntime;

    private async Task<IJSObjectReference> GetModuleAsync()
    {
        _module ??= await _jsRuntime.InvokeAsync<IJSObjectReference>(
            "import", "./js/cacheInterop.js");
        return _module;
    }

    // ── localStorage ─────────────────────────────────────────────────────────

    public async Task<double> LocalStorageWriteAsync(string key, string value)
    {
        double elapsed = await (await GetModuleAsync())
            .InvokeAsync<double>("localStorageWrite", key, value);

        if (elapsed <= QuotaSentinel)
            throw new InvalidOperationException(
                $"localStorage quota exceeded writing \"{key}\" ({value.Length:N0} chars).");

        return elapsed;
    }

    public async Task<ReadResult> LocalStorageReadAsync(string key)
        => await (await GetModuleAsync()).InvokeAsync<ReadResult>("localStorageRead", key);

    public async Task LocalStorageRemoveAsync(string key)
        => await (await GetModuleAsync()).InvokeVoidAsync("localStorageRemove", key);

    public async Task LocalStorageClearAsync()
        => await (await GetModuleAsync()).InvokeVoidAsync("localStorageClear");

    // ── sessionStorage ────────────────────────────────────────────────────────

    public async Task<double> SessionStorageWriteAsync(string key, string value)
    {
        double elapsed = await (await GetModuleAsync())
            .InvokeAsync<double>("sessionStorageWrite", key, value);

        if (elapsed <= QuotaSentinel)
            throw new InvalidOperationException(
                $"sessionStorage quota exceeded writing \"{key}\" ({value.Length:N0} chars). " +
                "Clear storage or reduce the payload size.");

        return elapsed;
    }

    public async Task<ReadResult> SessionStorageReadAsync(string key)
        => await (await GetModuleAsync()).InvokeAsync<ReadResult>("sessionStorageRead", key);

    public async Task SessionStorageRemoveAsync(string key)
        => await (await GetModuleAsync()).InvokeVoidAsync("sessionStorageRemove", key);

    public async Task SessionStorageClearAsync()
        => await (await GetModuleAsync()).InvokeVoidAsync("sessionStorageClear");

    // ── IndexedDB ─────────────────────────────────────────────────────────────

    public async Task<double> IndexedDbWriteAsync(string dbName, string storeName, string key, string value)
        => await (await GetModuleAsync()).InvokeAsync<double>("indexedDbWrite", dbName, storeName, key, value);

    public async Task<ReadResult> IndexedDbReadAsync(string dbName, string storeName, string key)
        => await (await GetModuleAsync()).InvokeAsync<ReadResult>("indexedDbRead", dbName, storeName, key);

    public async Task IndexedDbRemoveAsync(string dbName, string storeName, string key)
        => await (await GetModuleAsync()).InvokeVoidAsync("indexedDbRemove", dbName, storeName, key);

    public async Task IndexedDbClearAsync(string dbName, string storeName)
        => await (await GetModuleAsync()).InvokeVoidAsync("indexedDbClear", dbName, storeName);

    // ── Cache API ─────────────────────────────────────────────────────────────

    public async Task<double> CacheApiWriteAsync(string cacheName, string url, string value)
        => await (await GetModuleAsync()).InvokeAsync<double>("cacheApiWrite", cacheName, url, value);

    public async Task<ReadResult> CacheApiReadAsync(string cacheName, string url)
        => await (await GetModuleAsync()).InvokeAsync<ReadResult>("cacheApiRead", cacheName, url);

    public async Task CacheApiRemoveAsync(string cacheName, string url)
        => await (await GetModuleAsync()).InvokeVoidAsync("cacheApiRemove", cacheName, url);

    public async Task CacheApiClearAsync(string cacheName)
        => await (await GetModuleAsync()).InvokeVoidAsync("cacheApiClear", cacheName);

    // ── Cookies ───────────────────────────────────────────────────────────────

    public async Task<double> CookieWriteAsync(string name, string value, int days = 1)
        => await (await GetModuleAsync()).InvokeAsync<double>("cookieWrite", name, value, days);

    public async Task<ReadResult> CookieReadAsync(string name)
        => await (await GetModuleAsync()).InvokeAsync<ReadResult>("cookieRead", name);

    public async Task CookieRemoveAsync(string name)
        => await (await GetModuleAsync()).InvokeVoidAsync("cookieRemove", name);

    public async Task CookieClearAsync()
        => await (await GetModuleAsync()).InvokeVoidAsync("cookieClear");

    // ── Storage Snapshots (✨ Feature 1) ──────────────────────────────────────

    public async Task<Dictionary<string, string>> GetLocalStorageSnapshotAsync(string prefix = "bench_")
        => await (await GetModuleAsync())
            .InvokeAsync<Dictionary<string, string>>("getLocalStorageSnapshot", prefix);

    public async Task<Dictionary<string, string>> GetSessionStorageSnapshotAsync(string prefix = "bench_")
        => await (await GetModuleAsync())
            .InvokeAsync<Dictionary<string, string>>("getSessionStorageSnapshot", prefix);

    public async Task<Dictionary<string, string>> GetIndexedDbSnapshotAsync(string dbName, string storeName)
        => await (await GetModuleAsync())
            .InvokeAsync<Dictionary<string, string>>("getIndexedDbSnapshot", dbName, storeName);

    public async Task<Dictionary<string, string>> GetCacheApiSnapshotAsync(string cacheName)
        => await (await GetModuleAsync())
            .InvokeAsync<Dictionary<string, string>>("getCacheApiSnapshot", cacheName);

    public async Task<Dictionary<string, string>> GetCookieSnapshotAsync()
        => await (await GetModuleAsync())
            .InvokeAsync<Dictionary<string, string>>("getCookieSnapshot");

    // ── Disposal ──────────────────────────────────────────────────────────────

    public async ValueTask DisposeAsync()
    {
        if (_module is not null)
        {
            try { await _module.DisposeAsync(); }
            catch (JSDisconnectedException) { }
        }
    }
}

public sealed class ReadResult
{
    public string? Value { get; set; }
    public double ElapsedMs { get; set; }
}