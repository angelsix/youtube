namespace AngelSix.Themes.Default;

public partial class ThemeIconGallery
{
    /// <summary>Two halves of a disc for switching the page palette.</summary>
    public virtual string Contrast =>
        "M12 1 A11 11 0 1 0 12 23 A11 11 0 1 0 12 1 Z M12 3 A9 9 0 0 1 12 21 Z";

    public virtual string CodeMark =>
        "M8 4 L10 6 L4 12 L10 18 L8 20 L0 12 Z M16 4 L14 6 L20 12 L14 18 L16 20 L24 12 Z M13 1 L15 1 L11 23 L9 23 Z";

    public virtual string RampMark =>
        "M1 18 L8 10 L12 14 L20 6 L15 6 L15 4 L24 4 L24 13 L22 13 L22 7 L12 17 L8 13 L2 20 Z";

    public virtual string MedalMark =>
        "M12 1 A8 8 0 1 0 12 17 A8 8 0 1 0 12 1 Z M12 3 A6 6 0 1 1 12 15 A6 6 0 1 1 12 3 Z M6 15 L5 24 L12 21 L19 24 L18 15 L16 16 L16 21 L12 19 L8 21 L8 16 Z";

    public virtual string DemoMark =>
        "M4 3 H20 Q24 3 24 7 V17 Q24 21 20 21 H4 Q0 21 0 17 V7 Q0 3 4 3 Z M4 5 Q2 5 2 7 V17 Q2 19 4 19 H20 Q22 19 22 17 V7 Q22 5 20 5 Z M10 8 L17 12 L10 16 Z";
}
