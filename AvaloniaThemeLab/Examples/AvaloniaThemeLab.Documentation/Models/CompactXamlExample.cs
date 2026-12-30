using System.Collections.Generic;
using AngelSix.Mvvm;

namespace AvaloniaThemeLab.Documentation.Models;

/// <summary>One hover-linked chunk pairing Compact XAML with its expanded Standard Avalonia XAML.</summary>
public sealed partial class CompactXamlChunk(string groupId, string label, string compactCode, string standardCode, string? featureTip = null) : ViewModelBase
{
    #region Properties

    public string GroupId { get; } = groupId;
    public string Label { get; } = label;
    public string CompactCode { get; } = compactCode;
    public string StandardCode { get; } = standardCode;
    public string FeatureTip { get; } = featureTip ?? label;

    #endregion Properties

    #region Observable Properties

    [Observable]
    public partial bool IsHighlighted { get; set; }

    [Observable]
    public partial bool IsDimmed { get; set; }

    #endregion Observable Properties
}

/// <summary>One interactive Compact XAML vs Standard Avalonia XAML example.</summary>
public sealed record CompactXamlExample(string Id, string Title, string Summary, IReadOnlyList<CompactXamlChunk> Chunks);
