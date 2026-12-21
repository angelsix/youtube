namespace AvaloniaThemeLab.Documentation.Models;

/// <summary>A lesson points to a compiled preview. Displayed source is never executed.</summary>
public sealed record TourLesson(string Section, string Name, string Description, string Exercise,
    string Preview, string Code, string Language = "XAML")
{
    #region Methods

    public bool Matches(string query) => query.Split(' ', StringSplitOptions.RemoveEmptyEntries)
        .All(word => Name.Contains(word.Replace("colour", "color", StringComparison.OrdinalIgnoreCase), StringComparison.OrdinalIgnoreCase) ||
                     Name.Contains(word, StringComparison.OrdinalIgnoreCase) ||
                     Section.Contains(word, StringComparison.OrdinalIgnoreCase) ||
                     Description.Contains(word, StringComparison.OrdinalIgnoreCase) ||
                     Exercise.Contains(word, StringComparison.OrdinalIgnoreCase));

    #endregion Methods
}
