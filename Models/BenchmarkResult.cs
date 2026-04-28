namespace ClientCache.Models;

public sealed class BenchmarkResult
{
    public CacheMethod Method { get; init; }
    public string Operation { get; init; } = string.Empty;
    public double FirstFactorMs { get; init; }
    public double SecondFactorMs { get; init; }
    public int PayloadSizeBytes { get; init; }
    public int Iterations { get; init; }

    public double OverheadRatio =>
        SecondFactorMs > 0 ? FirstFactorMs / SecondFactorMs : 0;
}