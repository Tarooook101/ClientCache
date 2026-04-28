namespace ClientCache.Services;

public interface IBenchmarkEngine
{
    event Action<string>? OnStatusChanged;
    event Action<BenchmarkResult>? OnResultReady;

    event Func<CacheMethod, Task>? OnBeforeClear;
    Task<List<BenchmarkResult>> RunSpeedBenchmarkAsync(BenchmarkConfig config);
    Task<List<CapacityResult>> RunCapacityBenchmarkAsync();
}