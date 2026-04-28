namespace ClientCache.Models;

public sealed class BenchmarkConfig
{
    public int PayloadSizeBytes { get; set; } = 1024;
    public int Iterations { get; set; } = 100;

    public bool PauseBeforeClear { get; set; } = false;

    public string GeneratePayload() => GeneratePayload(PayloadSizeBytes);
    public static string GeneratePayload(int sizeBytes) => new string('X', sizeBytes);
}