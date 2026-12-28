using System.Windows.Input;
using AngelSix.ThemeEngine;
using AngelSix.ThemeEngine.Generated;
using Avalonia;
using Avalonia.Controls;

namespace AngelSix.Themes.CleanJuice;

/// <summary>CleanJuice hardware feature tier (Core, Pro, Ultra) mapped to its signature accent hue.</summary>
public enum CleanJuiceTier
{
    Core,
    Pro,
    Ultra
}

/// <summary>CleanJuice Core / Pro / Ultra selectable tier pill and live status badge with optional glowing lightning accent.</summary>
public partial class TierPill : UserControl
{
    #region Properties

    public static readonly StyledProperty<CleanJuiceTier> TierProperty =
        AvaloniaProperty.Register<TierPill, CleanJuiceTier>(nameof(Tier), CleanJuiceTier.Core);

    public static readonly StyledProperty<AccentKind> ResolvedAccentProperty =
        AvaloniaProperty.Register<TierPill, AccentKind>(nameof(ResolvedAccent), AccentKind.Primary);

    public static readonly StyledProperty<ICommand?> CommandProperty =
        AvaloniaProperty.Register<TierPill, ICommand?>(nameof(Command));

    public static readonly StyledProperty<object?> CommandParameterProperty =
        AvaloniaProperty.Register<TierPill, object?>(nameof(CommandParameter));

    /// <summary>CleanJuice tier controlling the pill's default accent hue (Core = Primary cyan, Pro = Destructive fast-charge pink, Ultra = Warning gold).</summary>
    public CleanJuiceTier Tier
    {
        get => GetValue(TierProperty);
        set => SetValue(TierProperty, value);
    }

    /// <summary>Computed <see cref="AccentKind"/> derived from <see cref="Tier"/>.</summary>
    public AccentKind ResolvedAccent
    {
        get => GetValue(ResolvedAccentProperty);
        private set => SetValue(ResolvedAccentProperty, value);
    }

    /// <summary>Display label inside the pill (e.g., "Core", "Pro", "Ultra", or a live status string).</summary>
    [Styled(Default = "Core")]
    public partial string Label { get; set; }

    /// <summary>Whether this tier pill is currently selected/active.</summary>
    [Styled]
    public partial bool IsSelected { get; set; }

    /// <summary>Whether to show a live status indicator dot before the label.</summary>
    [Styled(Default = true)]
    public partial bool ShowLiveDot { get; set; }

    /// <summary>Whether to show the CleanJuice lightning bolt icon inside the pill.</summary>
    [Styled]
    public partial bool ShowBolt { get; set; }

    /// <summary>Optional command invoked when the pill is clicked.</summary>
    public ICommand? Command
    {
        get => GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    /// <summary>Optional command parameter passed to <see cref="Command"/>.</summary>
    public object? CommandParameter
    {
        get => GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }

    #endregion Properties

    #region Constructors

    public TierPill()
    {
        InitializeComponent();
        UpdateResolvedAccent();
    }

    #endregion Constructors

    #region Methods

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == TierProperty)
            UpdateResolvedAccent();
    }

    private void UpdateResolvedAccent()
    {
        ResolvedAccent = Tier switch
        {
            CleanJuiceTier.Pro => AccentKind.Destructive,
            CleanJuiceTier.Ultra => AccentKind.Warning,
            _ => AccentKind.Primary
        };
    }

    #endregion Methods
}
