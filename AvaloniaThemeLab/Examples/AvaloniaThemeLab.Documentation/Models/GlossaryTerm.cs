namespace AvaloniaThemeLab.Documentation.Models;

/// <summary>One searchable entry in the Glossary page.</summary>
public sealed record GlossaryTerm(string Term, string Kind, string ShortDescription, string Details, string? ExampleCode = null)
{
    #region Properties

    public TourLesson? Lesson { get; init; }
    public string Category => Kind switch
    {
        "Core" or "Sizes" or "Attribute" or "XAML" or "MVVM" or "Build" => Kind,
        "Widget workshop" => "Widgets",
        "Hosted parts" => "Parts",
        "First steps" or "Colour and identity" or "Bindings and skins" or "Build a site" => "Concepts",
        "Layout and layers" => "Layout",
        _ => "Controls"
    };

    public string Language => Kind switch
    {
        "XAML" or "Sizes" => "XAML",
        "Core" or "MVVM" or "Attribute" => "C#",
        _ => Lesson?.Language ?? "text"
    };
    public string Code => ExampleCode ?? Lesson?.Code ?? "";
    public string CodeLanguage => ExampleCode is null ? Lesson?.Language ?? Language : Language;

    #endregion Properties

    #region Methods

    public bool Matches(string word) =>
        Contains(word) || Contains(word.Replace("colour", "color", StringComparison.OrdinalIgnoreCase));

    private bool Contains(string word) =>
        Term.Contains(word, StringComparison.OrdinalIgnoreCase) ||
        ShortDescription.Contains(word, StringComparison.OrdinalIgnoreCase) ||
        Kind.Contains(word, StringComparison.OrdinalIgnoreCase) ||
        Details.Contains(word, StringComparison.OrdinalIgnoreCase) ||
        Code.Contains(word, StringComparison.OrdinalIgnoreCase);

    public int Rank(string query)
    {
        var name = Term.Trim('[', ']');
        var compact = query.Trim('[', ']').Replace(" ", "").Replace("colour", "color", StringComparison.OrdinalIgnoreCase);
        if (name.Equals(compact, StringComparison.OrdinalIgnoreCase))
            return 0;
        if (name.Equals(query.Trim('[', ']'), StringComparison.OrdinalIgnoreCase))
            return 0;
        if (name.StartsWith(query, StringComparison.OrdinalIgnoreCase))
            return 1;
        return name.Contains(query, StringComparison.OrdinalIgnoreCase) ? 2 : 3;
    }

    #endregion Methods
}
