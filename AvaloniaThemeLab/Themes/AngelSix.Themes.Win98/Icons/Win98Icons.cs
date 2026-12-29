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

    /// <summary>Classic 4-pane Windows 98 flag for the Start button.</summary>
    public virtual string Win98WindowsFlag => "M1,2 L7,1 V7 H1 Z M8,1 L15,0 V7 H8 Z M1,8 H7 V14 L1,13 Z M8,8 H15 V15 L8,14 Z";

    /// <summary>Classic Notepad lined sheet icon.</summary>
    public virtual string Win98Notepad => "M2,1 H14 V15 H2 Z M4,4 H12 V5 H4 Z M4,7 H12 V8 H4 Z M4,10 H10 V11 H4 Z";

    /// <summary>Classic Recycle Bin desktop icon.</summary>
    public virtual string Win98RecycleBin => "M4,2 H12 V4 H14 V5 H2 V4 H4 Z M3,6 H13 L12,15 H4 Z M6,8 V13 H7 V8 Z M9,8 V13 H10 V8 Z";

    /// <summary>Classic System Properties / Settings gear icon.</summary>
    public virtual string Win98Settings => "M6,1 H10 V3 L12,4 L14,2.5 L15.5,4.5 L14,6.5 V9.5 L15.5,11.5 L14,13.5 L12,12 L10,13 V15 H6 V13 L4,12 L2,13.5 L0.5,11.5 L2,9.5 V6.5 L0.5,4.5 L2,2.5 L4,4 L6,3 Z M6,6 V10 H10 V6 Z";

    /// <summary>Classic Run dialog icon.</summary>
    public virtual string Win98Run => "M1,3 H15 V13 H1 Z M2,5 V12 H14 V5 Z M4,7 L7,9 L4,11 Z M8,10 H12 V11 H8 Z";

    /// <summary>Classic Shut Down power icon.</summary>
    public virtual string Win98Shutdown => "M7,1 H9 V8 H7 Z M4,3.5 A5.5,5.5 0 1 0 12,3.5 L10.6,4.9 A3.5,3.5 0 1 1 5.4,4.9 Z";

    /// <summary>Classic system tray speaker icon.</summary>
    public virtual string Win98Speaker => "M2,6 H5 L9,2 V14 L5,10 H2 Z M11,5 A4,4 0 0 1 11,11 M13,3 A7,7 0 0 1 13,13";

    /// <summary>Classic Minesweeper naval mine icon.</summary>
    public virtual string Win98Mine => "M7,1 H9 V3 H11 V4 H12 V2 H13 V5 H15 V7 H13 V9 H15 V11 H13 V14 H12 V12 H11 V13 H9 V15 H7 V13 H5 V12 H4 V14 H3 V11 H1 V9 H3 V7 H1 V5 H3 V2 H4 V4 H5 V3 H7 Z M5,5 H7 V7 H5 Z";

    /// <summary>Classic Minesweeper warning flag icon.</summary>
    public virtual string Win98Flag => "M7,1 H9 V12 H12 V14 H4 V12 H7 Z M7,2 L2,5 L7,8 Z";

    /// <summary>Classic Internet Explorer globe and orbit icon.</summary>
    public virtual string Win98Internet => "M8,1 A7,7 0 1 1 7.99,1 Z M3,8 H13 M8,1 V15 M4,4 Q8,6 12,4 M4,12 Q8,10 12,12";

    /// <summary>Classic browser Refresh circular arrow icon.</summary>
    public virtual string Win98Refresh => "M8,2 A6,6 0 1 0 14,8 H12 A4,4 0 1 1 8,4 V7 L12,3.5 L8,0 Z";

    /// <summary>Classic browser Home house icon.</summary>
    public virtual string Win98Home => "M8,1 L1,8 H3 V15 H7 V10 H9 V15 H13 V8 H15 Z";

    /// <summary>Classic browser Stop octagon icon.</summary>
    public virtual string Win98Stop => "M5,1 H11 L15,5 V11 L11,15 H5 L1,11 V5 Z M5,5 L11,11 M11,5 L5,11";

    #endregion Properties
}
