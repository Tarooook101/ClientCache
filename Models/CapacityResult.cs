namespace ClientCache.Models;

public sealed class CapacityResult
{
    public CacheMethod Method { get; init; }
    public long MaxBytesStored { get; init; }
    public string FormattedCapacity => FormatBytes(MaxBytesStored);
    public bool HitQuotaLimit { get; init; }
    public string? ErrorMessage { get; init; }

    private static string FormatBytes(long bytes) => bytes switch
    {
        >= 1_073_741_824 => $"{bytes / 1_073_741_824.0:F2} GB",
        >= 1_048_576 => $"{bytes / 1_048_576.0:F2} MB",
        >= 1_024 => $"{bytes / 1_024.0:F2} KB",
        _ => $"{bytes} B"
    };
}