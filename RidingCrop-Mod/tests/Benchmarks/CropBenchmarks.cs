using BenchmarkDotNet.Attributes;

namespace RidingCrop.Benchmarks;

/// <summary>Crop stat formulas, asked when an item tooltip or a hit is built.</summary>
// Runs: key press
[MemoryDiagnoser]
public class CropBenchmarks
{
    [Benchmark]
    public float Blunt()
    {
        return CropBalance.Blunt(3);
    }

    [Benchmark]
    public float BluntAtQuality()
    {
        return CropBalance.BluntAtQuality(3, 4);
    }

    [Benchmark]
    public float BleedPerSecond()
    {
        return CropBalance.BleedPerSecond(3);
    }

    [Benchmark]
    public float StaggerMultiplier()
    {
        return CropBalance.StaggerMultiplier(3);
    }
}
