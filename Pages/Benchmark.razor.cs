using Microsoft.AspNetCore.Components;

namespace ClientCache.Pages;

public partial class Benchmark : IDisposable
{
    private BenchmarkConfig Config { get; set; } = new();
    private List<BenchmarkResult> Results { get; set; } = new();
    private bool IsRunning { get; set; }
    private string StatusMessage { get; set; } = string.Empty;

    [Inject] private StorageSnapshotService SnapshotService { get; set; } = default!;
    private bool ShowInspectorModal { get; set; }
    private CacheMethod InspectorMethod { get; set; }
    private Dictionary<string, string> InspectorSnapshot { get; set; } = new();
    private TaskCompletionSource? _inspectorTcs;

    private int PayloadSizeExponent
    {
        get => (int)Math.Log2(Config.PayloadSizeBytes);
        set => Config.PayloadSizeBytes = (int)Math.Pow(2, value);
    }

    protected override void OnInitialized()
    {
        BenchmarkEngine.OnStatusChanged += HandleStatusChanged;
        BenchmarkEngine.OnResultReady += HandleResultReady;
        BenchmarkEngine.OnBeforeClear += HandleBeforeClearAsync;
    }

    private async Task RunBenchmark()
    {
        IsRunning = true;
        Results.Clear();
        StatusMessage = string.Empty;
        StateHasChanged();

        try
        {
            await BenchmarkEngine.RunSpeedBenchmarkAsync(Config);
        }
        catch (Exception ex)
        {
            StatusMessage = $"❌ Error: {ex.Message}";
        }
        finally
        {
            IsRunning = false;
            StateHasChanged();
        }
    }

    private void ClearResults()
    {
        Results.Clear();
        StatusMessage = string.Empty;
    }

    private void HandleStatusChanged(string status)
    {
        StatusMessage = status;
        InvokeAsync(StateHasChanged);
    }

    private void HandleResultReady(BenchmarkResult result)
    {
        Results.Add(result);
        InvokeAsync(StateHasChanged);
    }

    private async Task HandleBeforeClearAsync(CacheMethod method)
    {
        InspectorMethod = method;
        InspectorSnapshot = await SnapshotService.GetSnapshotAsync(method);
        ShowInspectorModal = true;
        _inspectorTcs = new TaskCompletionSource();
        await InvokeAsync(StateHasChanged);

        await _inspectorTcs.Task;
    }

    private void HandleContinue()
    {
        ShowInspectorModal = false;
        _inspectorTcs?.TrySetResult();
        InvokeAsync(StateHasChanged);
    }

    private double GetMaxTime() =>
        Results.Count == 0 ? 1 : Results.Max(r => Math.Max(r.FirstFactorMs, r.SecondFactorMs));

    private BenchmarkResult? GetFastestMethod(string operation)
    {
        var filtered = Results.Where(r => r.Operation == operation).ToList();
        return filtered.Count == 0 ? null : filtered.MinBy(r => r.SecondFactorMs);
    }

    private BenchmarkResult? GetHighestOverhead() =>
        Results.Count == 0 ? null : Results.MaxBy(r => r.OverheadRatio);

    private static string GetOverheadColor(double ratio) => ratio switch
    {
        <= 1.2 => "#10b981",
        <= 2.0 => "#f59e0b",
        _ => "#ef4444"
    };

    private static string FormatBytes(int bytes) => bytes switch
    {
        >= 1_048_576 => $"{bytes / 1_048_576.0:F0} MB",
        >= 1_024 => $"{bytes / 1_024.0:F0} KB",
        _ => $"{bytes} B"
    };

    public void Dispose()
    {
        BenchmarkEngine.OnStatusChanged -= HandleStatusChanged;
        BenchmarkEngine.OnResultReady -= HandleResultReady;
        BenchmarkEngine.OnBeforeClear -= HandleBeforeClearAsync;
    }
}