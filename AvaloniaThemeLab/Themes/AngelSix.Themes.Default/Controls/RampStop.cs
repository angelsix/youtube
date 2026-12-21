using AngelSix.ThemeEngine;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Media;

namespace AngelSix.Themes.Default;

/// <summary>Reports the resolved colour, including changes of accent and palette.</summary>
[UiSnippet(Exclude = true)]
public sealed class RampStop : Border
{
    #region Methods

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property != BackgroundProperty)
            return;

        var value = Background is ISolidColorBrush brush ? $"#{brush.Color.R:X2}{brush.Color.G:X2}{brush.Color.B:X2}" : null;
        ToolTip.SetTip(this, value);
        AutomationProperties.SetName(this, value);
    }

    #endregion Methods
}
