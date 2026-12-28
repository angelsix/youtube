using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Threading;

namespace AvaloniaThemeLab.Showcase.Services;

/// <summary>Decoupled simulated hardware telemetry source that streams smooth live bench samples on a timer.</summary>
public sealed class BenchDemoDataSource
{
    #region Fields

    private readonly DispatcherTimer _timer;
    private int _step;

    #endregion Fields

    #region Events

    public event Action<int>? Tick;

    #endregion Events

    #region Properties

    public bool IsRunning => _timer.IsEnabled;

    #endregion Properties

    #region Constructors

    public BenchDemoDataSource(TimeSpan? interval = null)
    {
        // StreamJBC-matched 500ms cadence paired with linear interpolation for continuous 60fps flow.
        _timer = new DispatcherTimer { Interval = interval ?? TimeSpan.FromMilliseconds(500) };
        _timer.Tick += (_, _) =>
        {
            _step++;
            Tick?.Invoke(_step);
        };
    }

    #endregion Constructors

    #region Methods

    public void Start()
    {
        if (!_timer.IsEnabled)
            _timer.Start();
    }

    public void Stop()
    {
        if (_timer.IsEnabled)
            _timer.Stop();
    }

    public static (IReadOnlyList<double> Waveform, double LatestReading) NextFrame(
        IReadOnlyList<double> current,
        IReadOnlyList<double> baseline,
        int step)
    {
        if (baseline.Count == 0)
            return (baseline, 0);

        var source = current.Count == baseline.Count ? current : baseline;
        var span = Math.Max(0.004, (baseline.Max() - baseline.Min()) * 0.08);
        var next = new double[source.Count];

        // True rolling strip-chart shift: keep existing samples intact and append one new sample at the right edge.
        for (var i = 0; i < source.Count - 1; i++)
            next[i] = source[i + 1];

        var sampleBase = baseline[step % baseline.Count];
        var microDrift = Math.Sin(step * 0.37) * span * 0.45;
        next[^1] = sampleBase + microDrift;
        return (next, next[^1]);
    }

    #endregion Methods
}