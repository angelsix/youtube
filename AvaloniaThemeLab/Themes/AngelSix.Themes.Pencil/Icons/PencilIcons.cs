using AngelSix.ThemeEngine;
using AngelSix.Themes.Default;

namespace AngelSix.Themes.Pencil;

/// <summary>Uneven double strokes for the two scrollbar line buttons.</summary>
[IconGallery]
public class PencilIcons : ThemeIconGallery
{
    #region Properties

    public virtual string SketchUp =>
        "M1 14 Q5 9 11 2 L13 1 Q18 6 23 13 L22 15 Q17 10 12 4 Q6 11 2 15 Z M3 16 Q8 11 12 6 L20 15 L12 8 Q7 14 3 16 Z M11 5 L13 6 L12 23 L10.5 21 Z";

    public virtual string SketchDown =>
        "M1 10 Q6 14 12 20 L21 9 L23 10 Q18 17 12 23 Q6 19 1 12 Z M4 9 Q9 13 12 16 L20 8 L12 18 Z M11 1 L13 2 L12 20 L10 17 Z";

    #endregion Properties
}
