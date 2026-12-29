using AngelSix.ThemeEngine;
using AngelSix.Themes.Default;

namespace AngelSix.Themes.System7;

/// <summary>Crisp 1-bit pixel-aligned icons for Classic Mac OS System 7 chrome and controls.</summary>
[IconGallery]
public class System7Icons : ThemeIconGallery
{
    #region Properties

    /// <summary>Classic Macintosh menu-bar apple silhouette.</summary>
    public virtual string AppleMark =>
        "M12 2 C13.5 0.5 16 0.2 17 0.2 C17 2.2 15.6 4.2 13.8 5.2 C12.6 5.8 11.4 5.5 11.4 5.5 C11.4 5.5 11 3.3 12 2 Z M15.6 6.5 C17.8 6.5 19.6 7.8 20.5 9.2 C18.2 10.6 18.6 14 21 15.2 C20.2 17.2 19 19.2 17.4 20.8 C16.4 21.8 15.3 22 14.1 21.4 C13 20.9 11.8 20.9 10.6 21.4 C9.4 22 8.2 21.7 7.2 20.7 C4.4 17.8 3.2 12.6 5.4 9.2 C6.5 7.4 8.4 6.4 10.3 6.5 C11.6 6.5 12.6 7.3 13.3 7.3 C14 7.3 14.6 6.5 15.6 6.5 Z";

    /// <summary>Classic System 7 checkbox diagonal X mark (also replaces the default Checkmark glyph).</summary>
    public override string Checkmark => CheckMarkX;

    /// <summary>Classic System 7 checkbox diagonal X mark.</summary>
    public virtual string CheckMarkX =>
        "M2 2 L4 2 L12 10 L20 2 L22 2 L22 4 L14 12 L22 20 L22 22 L20 22 L12 14 L4 22 L2 22 L2 20 L10 12 L2 4 Z";

    /// <summary>Classic System 7 downward dropdown triangle.</summary>
    public virtual string DropDownArrow =>
        "M3 7 L21 7 L12 17 Z";

    /// <summary>Classic System 7 outlined up arrow for vertical scrollbar top button.</summary>
    public virtual string ClassicArrowUp =>
        "M12 3 L21 12 L16 12 L16 20 L8 20 L8 12 L3 12 Z M12 6 L7 11 L10 11 L10 18 L14 18 L14 11 L17 11 Z";

    /// <summary>Classic System 7 outlined down arrow for vertical scrollbar bottom button.</summary>
    public virtual string ClassicArrowDown =>
        "M12 21 L3 12 L8 12 L8 4 L16 4 L16 12 L21 12 Z M12 18 L17 13 L14 13 L14 6 L10 6 L10 13 L7 13 Z";

    /// <summary>Classic System 7 outlined left arrow for horizontal scrollbar left button.</summary>
    public virtual string ClassicArrowLeft =>
        "M3 12 L12 3 L12 8 L20 8 L20 16 L12 16 L12 21 Z M6 12 L11 17 L11 14 L18 14 L18 10 L11 10 L11 7 Z";

    /// <summary>Classic System 7 outlined right arrow for horizontal scrollbar right button.</summary>
    public virtual string ClassicArrowRight =>
        "M21 12 L12 21 L12 16 L4 16 L4 8 L12 8 L12 3 Z M18 12 L13 7 L13 10 L6 10 L6 14 L13 14 L13 17 Z";

    /// <summary>Classic System 7 zoom box nested square icon.</summary>
    public virtual string ZoomBox =>
        "M2 2 L22 2 L22 22 L2 22 Z M4 4 L4 20 L20 20 L20 4 Z M4 4 L13 4 L13 13 L4 13 Z M6 6 L6 11 L11 11 L11 6 Z";

    /// <summary>Classic System 7 Caution alert triangle with exclamation mark.</summary>
    public virtual string AlertCaution =>
        "M12 2 L23 21 L1 21 Z M12 5.5 L4.2 19 L19.8 19 Z M11 9 L13 9 L13 14.5 L11 14.5 Z M11 16 L13 16 L13 18 L11 18 Z";

    /// <summary>Classic System 7 Stop alert octagon.</summary>
    public virtual string AlertStop =>
        "M7.5 2 L16.5 2 L22 7.5 L22 16.5 L16.5 22 L7.5 22 L2 16.5 L2 7.5 Z M8.5 4 L4 8.5 L4 15.5 L8.5 20 L15.5 20 L20 15.5 L20 8.5 L15.5 4 Z M8 10.5 L16 10.5 L16 13.5 L8 13.5 Z";

    /// <summary>Classic Macintosh floppy / hard disk icon.</summary>
    public virtual string ClassicDisk =>
        "M3 2 L18 2 L21 5 L21 22 L3 22 Z M5 4 L5 20 L19 20 L19 6 L17 4 Z M7 4 L15 4 L15 10 L7 10 Z M12 5 L14 5 L14 9 L12 9 Z M7 13 L17 13 L17 20 L7 20 Z";

    /// <summary>Classic Macintosh Finder folder icon.</summary>
    public virtual string ClassicFolder =>
        "M2 5 L9 5 L11 7 L22 7 L22 20 L2 20 Z M4 7 L4 18 L20 18 L20 9 L10.2 9 L8.2 7 Z";

    /// <summary>Classic Macintosh Finder document icon.</summary>
    public virtual string ClassicDocument =>
        "M4 2 L15 2 L20 7 L20 22 L4 22 Z M6 4 L6 20 L18 20 L18 8 L14 8 L14 4 Z M8 11 L16 11 L16 12.5 L8 12.5 Z M8 14.5 L16 14.5 L16 16 L8 16 Z";

    /// <summary>Classic Macintosh Finder Trash icon.</summary>
    public virtual string ClassicTrash =>
        "M9 2 L15 2 L15 4 L20 4 L20 6 L4 6 L4 4 L9 4 Z M6 7 L18 7 L17 22 L7 22 Z M8 9 L8.7 20 L15.3 20 L16 9 Z M10 10 L11 10 L11 19 L10 19 Z M13 10 L14 10 L14 19 L13 19 Z";

    /// <summary>Classic Macintosh SimpleText document with pen icon.</summary>
    public virtual string ClassicSimpleText =>
        "M3 2 L14 2 L19 7 L19 22 L3 22 Z M5 4 L5 20 L17 20 L17 8 L13 8 L13 4 Z M7 10 L15 10 L15 11.5 L7 11.5 Z M7 13.5 L15 13.5 L15 15 L7 15 Z M7 17 L12 17 L12 18.5 L7 18.5 Z";

    /// <summary>Classic Macintosh Calculator desk accessory icon.</summary>
    public virtual string ClassicCalculator =>
        "M4 2 L20 2 L20 22 L4 22 Z M6 4 L6 20 L18 20 L18 4 Z M7.5 5.5 L16.5 5.5 L16.5 9.5 L7.5 9.5 Z M8.5 6.5 L8.5 8.5 L15.5 8.5 L15.5 6.5 Z M7.5 11.5 L10 11.5 L10 14 L7.5 14 Z M11 11.5 L13.5 11.5 L13.5 14 L11 14 Z M14.5 11.5 L16.5 11.5 L16.5 14 L14.5 14 Z M7.5 15.5 L10 15.5 L10 18 L7.5 18 Z M11 15.5 L13.5 15.5 L13.5 18 L11 18 Z M14.5 15.5 L16.5 15.5 L16.5 18 L14.5 18 Z";

    /// <summary>Classic Macintosh Control Panels folder with slider icon.</summary>
    public virtual string ClassicControlPanels =>
        "M2 5 L9 5 L11 7 L22 7 L22 20 L2 20 Z M4 7 L4 18 L20 18 L20 9 L10.2 9 L8.2 7 Z M7 11 L17 11 L17 12.5 L7 12.5 Z M9 10 L11 10 L11 13.5 L9 13.5 Z M7 15 L17 15 L17 16.5 L7 16.5 Z M13 14 L15 14 L15 17.5 L13 17.5 Z";

    /// <summary>Classic Happy Mac icon.</summary>
    public virtual string HappyMac =>
        "M4 2 L20 2 L20 22 L4 22 Z M6 4 L6 20 L18 20 L18 4 Z M7.5 6 L16.5 6 L16.5 13 L7.5 13 Z M9 7.5 L9 11.5 L15 11.5 L15 7.5 Z M10 8.5 L11 8.5 L11 9.5 L10 9.5 Z M13 8.5 L14 8.5 L14 9.5 L13 9.5 Z M10 10.2 L14 10.2 L14 11 L10 11 Z M13 16 L16.5 16 L16.5 17.5 L13 17.5 Z";

    #endregion Properties
}
