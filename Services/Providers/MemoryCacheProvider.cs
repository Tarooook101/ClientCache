namespace ClientCache.Services.Providers;

public sealed class MemoryCacheProvider : ICacheProvider
{
    private readonly Dictionary<string, string> _store = new();

    public CacheMethod Method => CacheMethod.MemoryCache;

    public Task<double> WriteAsync(string key, string value)
    {
        Stopwatch sw = Stopwatch.StartNew();
        _store[key] = value;
        sw.Stop();
        return Task.FromResult(sw.Elapsed.TotalMilliseconds);
    }

    public Task<(string? Value, double ElapsedMs)> ReadAsync(string key)
    {
        Stopwatch sw = Stopwatch.StartNew();
        _store.TryGetValue(key, out string? value);
        sw.Stop();
        return Task.FromResult((value, sw.Elapsed.TotalMilliseconds));
    }

    public Task RemoveAsync(string key)
    {
        _store.Remove(key);
        return Task.CompletedTask;
    }

    public Task ClearAsync()
    {
        _store.Clear();
        return Task.CompletedTask;
    }
}