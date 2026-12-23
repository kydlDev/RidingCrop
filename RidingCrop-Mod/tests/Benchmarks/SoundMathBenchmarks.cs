using System;
using BenchmarkDotNet.Attributes;

namespace RidingCrop.Benchmarks;

/// <summary>The whip-crack sound pipeline: runs once per sound at start-up (comparison axis: clip length).</summary>
// Runs: game start
[MemoryDiagnoser]
public class SoundMathBenchmarks
{
    private readonly int _channels = 2;
    private readonly int _frequency = 44100;
    private float[] _data;

    [Params(44100, 441000)] public int Samples { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var rnd = new Random(7);
        _data = new float[Samples];
        for (int i = 0; i < _data.Length; i++)
        {
            double env = i < 8000 ? 0.02 : Math.Exp(-(i - 8000) / 20000.0);
            _data[i] = (float)((rnd.NextDouble() * 2 - 1) * env);
        }
    }

    [Benchmark]
    public float Peak()
    {
        return SoundMath.Peak(_data);
    }

    [Benchmark]
    public int OnsetFrame()
    {
        return SoundMath.OnsetFrame(_data, _channels, SoundMath.Peak(_data), SoundMath.OnsetFraction);
    }

    [Benchmark]
    public float[] TrimAndNormalize()
    {
        return SoundMath.TrimAndNormalize(_data, _channels, _frequency, 4000, 2.5f);
    }

    [Benchmark]
    public float SoftLimit()
    {
        return SoundMath.SoftLimit(0.93f);
    }
}
