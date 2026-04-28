namespace ClientCache.Pages;

public partial class Capacity : IDisposable
{
    private List<CapacityResult> Results { get; set; } = new();
    private bool IsRunning { get; set; }
    private string StatusMessage { get; set; } = string.Empty;

    protected override void OnInitialized()
    {
        BenchmarkEngine.OnStatusChanged += HandleStatusChanged;
    }

    private async Task RunCapacityTest()
    {
        IsRunning = true;
        Results.Clear();
        StateHasChanged();

        try
        {
            Results = await BenchmarkEngine.RunCapacityBenchmarkAsync();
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

    private long GetMaxCapacity() =>
        Results.Count == 0 ? 1 : Results.Max(r => r.MaxBytesStored);

    public void Dispose()
    {
        BenchmarkEngine.OnStatusChanged -= HandleStatusChanged;
    }
}