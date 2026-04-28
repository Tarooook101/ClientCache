namespace ClientCache.Services;

public sealed class BenchmarkEngine : IBenchmarkEngine
{
    private readonly IEnumerable<ICacheProvider> _providers;

    public event Action<string>? OnStatusChanged;
    public event Action<BenchmarkResult>? OnResultReady;
    public event Func<CacheMethod, Task>? OnBeforeClear; 

    public BenchmarkEngine(IEnumerable<ICacheProvider> providers) => _providers = providers;

    public async Task<List<BenchmarkResult>> RunSpeedBenchmarkAsync(BenchmarkConfig config)
    {
        List<BenchmarkResult> results = new List<BenchmarkResult>();


        string payload = config.GeneratePayload();

        foreach (ICacheProvider provider in _providers)
        {
            string methodName = CacheMethodInfo.GetDisplayName(provider.Method);
            string effectivePayload = payload;
            if (provider.Method == CacheMethod.CookieStorage && payload.Length > 2048)
                effectivePayload = payload[..2048];

            try
            {
                await provider.ClearAsync();
                await Task.Delay(50);

                ReportStatus($"⏱️ {methodName} — Write First Factor...");
                double[] writeFirstTimes = new double[config.Iterations];
                for (int i = 0; i < config.Iterations; i++)
                    writeFirstTimes[i] = await provider.WriteAsync($"bench_w_{i}", effectivePayload);
                double writeFirstAvg = writeFirstTimes.Average();

                ReportStatus($"⏱️ {methodName} — Write Second Factor...");
                double[] writeSecondTimes = new double[config.Iterations];
                for (int i = 0; i < config.Iterations; i++)
                    writeSecondTimes[i] = await provider.WriteAsync($"bench_w_{i}", effectivePayload);
                double writeSecondAvg = writeSecondTimes.Average();

                BenchmarkResult writeResult = new BenchmarkResult
                {
                    Method = provider.Method,
                    Operation = "Write",
                    FirstFactorMs = writeFirstAvg,
                    SecondFactorMs = writeSecondAvg,
                    PayloadSizeBytes = effectivePayload.Length,
                    Iterations = config.Iterations
                };
                results.Add(writeResult);
                OnResultReady?.Invoke(writeResult);

                if (config.PauseBeforeClear && OnBeforeClear is not null)
                {
                    ReportStatus($"🔍 {methodName} — Paused. Inspect storage now, then click Continue.");
                    await OnBeforeClear.Invoke(provider.Method);
                }

                ReportStatus($"⏱️ {methodName} — Read First Factor...");
                double[] readFirstTimes = new double[config.Iterations];
                for (int i = 0; i < config.Iterations; i++)
                {
                    (string _, double elapsed) = await provider.ReadAsync($"bench_w_{i}");
                    readFirstTimes[i] = elapsed;
                }
                double readFirstAvg = readFirstTimes.Average();

                ReportStatus($"⏱️ {methodName} — Read Second Factor...");
                double[] readSecondTimes = new double[config.Iterations];
                for (int i = 0; i < config.Iterations; i++)
                {
                    (string _, double elapsed) = await provider.ReadAsync($"bench_w_{i}");
                    readSecondTimes[i] = elapsed;
                }
                double readSecondAvg = readSecondTimes.Average();

                BenchmarkResult readResult = new BenchmarkResult
                {
                    Method = provider.Method,
                    Operation = "Read",
                    FirstFactorMs = readFirstAvg,
                    SecondFactorMs = readSecondAvg,
                    PayloadSizeBytes = effectivePayload.Length,
                    Iterations = config.Iterations
                };
                results.Add(readResult);
                OnResultReady?.Invoke(readResult);

                await provider.ClearAsync();
            }
            catch (Exception ex)
            {
                ReportStatus($"❌ {methodName} — Error: {ex.Message}");
            }
        }

        ReportStatus("✅ Speed benchmark complete!");
        return results;
    }

    public async Task<List<CapacityResult>> RunCapacityBenchmarkAsync()
    {
        List<CapacityResult> results = new List<CapacityResult>();

        foreach (ICacheProvider provider in _providers)
        {
            string methodName = CacheMethodInfo.GetDisplayName(provider.Method);
            ReportStatus($"📏 Testing {methodName} capacity...");

            try
            {
                await provider.ClearAsync();
                await Task.Delay(50);

                long lastSuccessfulSize = 0;
                bool hitLimit = false;

                int maxTestSize = provider.Method == CacheMethod.CookieStorage
                    ? 8_192 : 67_108_864;

                int currentSize = 512;

                while (currentSize <= maxTestSize)
                {
                    try
                    {
                        string testPayload = BenchmarkConfig.GeneratePayload(currentSize);
                        await provider.WriteAsync("capacity_test", testPayload);

                        (string? readBack, double _) = await provider.ReadAsync("capacity_test");
                        if (readBack is null || readBack.Length != testPayload.Length)
                        {
                            hitLimit = true;
                            break;
                        }

                        lastSuccessfulSize = currentSize;
                        currentSize *= 2;

                        ReportStatus($"📏 {methodName} — {FormatBytes(lastSuccessfulSize)} OK, testing {FormatBytes(currentSize)}...");
                    }
                    catch (JSException) { hitLimit = true; break; }
                    catch (Exception) { hitLimit = true; break; }
                }

                if (!hitLimit && currentSize > maxTestSize)
                    lastSuccessfulSize = maxTestSize;

                await provider.ClearAsync();

                results.Add(new CapacityResult
                {
                    Method = provider.Method,
                    MaxBytesStored = lastSuccessfulSize,
                    HitQuotaLimit = hitLimit
                });

                ReportStatus($"📏 {methodName} — Max capacity: {FormatBytes(lastSuccessfulSize)}");
            }
            catch (Exception ex)
            {
                results.Add(new CapacityResult
                {
                    Method = provider.Method,
                    MaxBytesStored = 0,
                    HitQuotaLimit = false,
                    ErrorMessage = ex.Message
                });
                ReportStatus($"❌ {methodName} capacity test failed: {ex.Message}");
            }
        }

        ReportStatus("✅ Capacity benchmark complete!");
        return results;
    }

    private void ReportStatus(string message) => OnStatusChanged?.Invoke(message);

    private static string FormatBytes(long bytes) => bytes switch
    {
        >= 1_073_741_824 => $"{bytes / 1_073_741_824.0:F2} GB",
        >= 1_048_576 => $"{bytes / 1_048_576.0:F2} MB",
        >= 1_024 => $"{bytes / 1_024.0:F2} KB",
        _ => $"{bytes} B"
    };
}