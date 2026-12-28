using AngelSix.ThemeEngine;
using AngelSix.Themes.Default;

namespace AngelSix.Themes.Win98;

/// <summary>Pixel-authentic Windows 98 glyphs for window chrome, scrollbars, checkboxes, and classic UI.</summary>
[IconGallery]
public class Win98Icons : ThemeIconGallery
{
    #region Properties

    /// <summary>Classic 6x2 minimize bar.</summary>
    public virtual string Win98Minimize => "M0,7 H8 V9 H0 Z";

    /// <summary>Classic 9x9 maximize window frame with double top bar.</summary>
    public virtual string Win98Maximize => "M0,0 H9 V9 H0 Z M1,2 V8 H8 V2 Z";

    /// <summary>Classic overlapping restore windows glyph.</summary>
    public virtual string Win98Restore => "M2,0 H8 V6 H7 V2 H3 V3 H2 Z M0,3 H6 V9 H0 Z M1,5 V8 H5 V5 Z";

    /// <summary>Classic pixel-staircase close X glyph.</summary>
    public virtual string Win98Close => "M0,0 H2 V1 H3 V2 H5 V1 H6 V0 H8 V1 H7 V2 H6 V3 H5 V4 H6 V5 H7 V6 H8 V7 H6 V6 H5 V5 H3 V6 H2 V7 H0 V6 H1 V5 H2 V4 H3 V3 H2 V2 H1 V1 H0 Z";

    /// <summary>Classic pixel-art upward triangle for vertical scrollbar.</summary>
    public virtual string Win98ArrowUp => "M3,0 H4 V1 H5 V2 H6 V3 H7 V4 H0 V3 H1 V2 H2 V1 H3 Z";

    /// <summary>Classic pixel-art downward triangle for vertical scrollbar and ComboBox.</summary>
    public virtual string Win98ArrowDown => "M0,0 H7 V1 H6 V2 H5 V3 H4 V4 H3 V3 H2 V2 H1 V1 H0 Z";

    /// <summary>Classic pixel-art leftward triangle for horizontal scrollbar.</summary>
    public virtual string Win98ArrowLeft => "M3,0 H4 V7 H3 V6 H2 V5 H1 V4 H0 V3 H1 V2 H2 V1 H3 Z";

    /// <summary>Classic pixel-art rightward triangle for horizontal scrollbar and submenus.</summary>
    public virtual string Win98ArrowRight => "M0,0 H1 V1 H2 V2 H3 V3 H4 V4 H3 V5 H2 V6 H1 V7 H0 Z";

    /// <summary>Classic 7x7 pixel checkmark for CheckBox.</summary>
    public virtual string Win98Check => "M6,0 H7 V3 H6 V4 H5 V5 H4 V6 H3 V7 H2 V6 H1 V5 H0 V2 H1 V3 H2 V4 H3 V3 H4 V2 H5 V1 H6 Z";

    /// <summary>Classic computer monitor icon for window title bar and tree root.</summary>
    public virtual string Win98Computer => "M1,1 H15 V11 H1 Z M3,3 V9 H13 V3 Z M6,11 H10 V13 H12 V15 H4 V13 H6 Z";

    /// <summary>Classic closed folder icon for Explorer trees.</summary>
    public virtual string Win98Folder => "M1,2 H6 L8,4 H15 V13 H1 Z M2,5 V12 H14 V5 Z";

    /// <summary>Classic document icon for Explorer file lists.</summary>
    public virtual string Win98Document => "M2,1 H10 L14,5 V15 H2 Z M3,2 V14 H13 V6 H9 V2 Z";

    /// <summary>Classic exclamation triangle icon for Win98 alert dialogs.</summary>
    public virtual string Win98AlertWarning => "M7,1 L15,14 H1 Z M7,5 V9 H9 V5 Z M7,10.5 V12.5 H9 V10.5 Z";

    /// <summary>Classic info circle icon for Win98 dialogs.</summary>
    public virtual string Win98AlertInfo => "M8,1 A7,7 0 1 1 7.99,1 Z M7,4 V6 H9 V4 Z M7,7.5 V12 H9 V7.5 Z";

    #endregion Properties
}
