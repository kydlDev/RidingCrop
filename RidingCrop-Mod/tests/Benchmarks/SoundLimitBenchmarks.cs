using BenchmarkDotNet.Attributes;

namespace RidingCrop.Benchmarks;

/// <summary>The limit for one sample of the whip-crack sound; its cost does not depend on the clip.</summary>
// Runs: game start
[MemoryDiagnoser]
public class SoundLimitBenchmarks
{
    [Benchmark]
    public float SoftLimit()
    {
        return SoundMath.SoftLimit(0.93f);
    }
}
