using System;
using AngelSix.Mvvm;

namespace AvaloniaThemeLab.WidgetLibrary.ViewModels;

/// <summary>A single run of the intro, driven by the host's animation frames.</summary>
public sealed partial class IntroTimeline : ViewModelBase
{
    #region Fields

    private const string Invitation = "Start the journey";
    private const double ColourStart = 1550;
    private const double ColourDuration = 1200;
    private const double InvitationStart = ColourStart + ColourDuration + 150;
    private const double TypingStart = InvitationStart + 120;
    private const double TypingDuration = 780;
    private const double Finished = TypingStart + TypingDuration;
    private const double RevealDelay = 1000;
    private const double RevealDuration = 1000;
    private const double ReplayFade = 900;
    private const double ReplayPause = 1000;
    private Action<Action<TimeSpan>>? _request;
    private TimeSpan? _origin;
    private bool _leaving;
    private bool _replaying;

    #endregion Fields

    #region Properties

    [Observable] public partial bool IsOpen { get; private set; }
    [Observable, NotifyPropertyChangedFor(nameof(ReplayReady))] public partial bool Ready { get; private set; } = true;
    [Observable, NotifyPropertyChangedFor(nameof(ReplayReady))] public partial double ReplayOpacity { get; private set; } = 1;
    public bool ReplayReady => Ready && ReplayOpacity >= 1;
    [Observable] public partial double Fade { get; private set; } = 1;
    [Observable] public partial IntroFrame Frame { get; private set; } = At(Finished);

    [Observable] public partial double DrawingOpacity { get; private set; } = 1;
    public double PageOffset => (1 - PageOpacity) * 24;
    [Observable] public partial bool PageEnabled { get; private set; } = true;
    [Observable, NotifyPropertyChangedFor(nameof(PageOffset))] public partial double PageOpacity { get; private set; } = 1;

    #endregion Properties

    #region Commands

    public IRelayCommand BeginCommand => Command(() => Exit(false));
    public IRelayCommand ReplayCommand => Command(() => Exit(true));

    #endregion Commands

    #region Methods

    private void Exit(bool replay)
    {
        if (!Ready || (replay && !ReplayReady) || _request is null)
            return;
        Ready = false;
        PageEnabled = !replay;
        _leaving = !replay;
        _replaying = replay;
        _origin = null;
        if (ReplayOpacity >= 1)
            _request(Tick);
    }

    public void Play(Action<Action<TimeSpan>> requestFrame)
    {
        if (IsOpen)
            return;
        _request = requestFrame;
        _origin = null;
        _leaving = false;
        Fade = DrawingOpacity = 1;
        PageEnabled = false;
        PageOpacity = 0;
        _replaying = false;
        Frame = At(0);
        ReplayOpacity = 0;
        Ready = false;
        IsOpen = true;
        _request(Tick);
    }

    private void Tick(TimeSpan time)
    {
        _origin ??= time;
        var ms = (time - _origin.Value).TotalMilliseconds;
        if (_replaying)
        {
            DrawingOpacity = 1 - Smooth(ms / ReplayFade);
            if (ms >= ReplayFade && Frame.Card > 0)
            {
                Frame = At(0);
                ReplayOpacity = 0;
            }
            if (ms < ReplayFade + ReplayPause)
            {
                _request?.Invoke(Tick);
                return;
            }

            _replaying = false;
            DrawingOpacity = 1;
            _origin += TimeSpan.FromMilliseconds(ReplayFade + ReplayPause);
            ms -= ReplayFade + ReplayPause;
        }

        if (_leaving)
        {
            PageOpacity = Smooth(ms / 700);
            Fade = 1 - PageOpacity;
            if (ms >= 700)
            {
                IsOpen = false;
                _request = null;
                return;
            }
        }
        else
        {
            if (!Ready)
                Frame = At(ms);
            if (ms >= Finished)
            {
                Ready = true;
                ReplayOpacity = Smooth((ms - Finished - RevealDelay) / RevealDuration);
                if (ReplayOpacity >= 1)
                    return;
            }
        }
        _request?.Invoke(Tick);
    }

    private static double Smooth(double progress)
    {
        var t = Math.Clamp(progress, 0, 1);
        return t * t * (3 - 2 * t);
    }

    private static IntroFrame At(double ms)
    {
        double Progress(double start, double duration) => Ease((ms - start) / duration);
        double Draw(double start, double duration) => Smooth((ms - start) / duration);

        var count = (int)(Math.Clamp((ms - TypingStart) / TypingDuration, 0, 1) * Invitation.Length);
        return new IntroFrame(Progress(0, 850), Progress(300, 850), Progress(680, 850),
            Progress(InvitationStart, 700), Draw(120, 1800), Draw(440, 1810), Draw(1400, 860),
            Draw(ColourStart, ColourDuration), Draw(630, 1100), Draw(810, 1100), Invitation[..count]);
    }

    // Solve the site's cubic-bezier(.22, 1, .36, 1) for elapsed time.
    private static double Ease(double time)
    {
        if (time <= 0 || time >= 1)
            return Math.Clamp(time, 0, 1);
        double low = 0, high = 1;
        for (var i = 0; i < 14; i++)
        {
            var t = (low + high) / 2;
            var x = 3 * t * (1 - t) * (0.22 * (1 - t) + 0.36 * t) + t * t * t;
            if (x < time)
                low = t;
            else
                high = t;
        }
        return 1 - Math.Pow(1 - high, 3);
    }

    #endregion Methods
}

public sealed record IntroFrame(double Card, double Title, double Subtitle, double Action, double Six,
    double Splash, double Drops, double Fill, double Underline, double Echo, string Prompt)
{
    #region Properties

    public double CardOffset => 14 * (1 - Card);
    public double TitleOffset => 14 * (1 - Title);
    public double SubtitleOffset => 14 * (1 - Subtitle);
    public double ActionOffset => 14 * (1 - Action);

    #endregion Properties
}
