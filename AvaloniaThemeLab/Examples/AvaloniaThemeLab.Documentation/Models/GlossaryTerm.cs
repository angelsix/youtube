namespace AvaloniaThemeLab.Documentation.Models;

/// <summary>One searchable entry in the Glossary page.</summary>
public sealed record GlossaryTerm(string Term, string Kind, string ShortDescription, string Details, string? ExampleCode = null)
{
    #region Properties

    public string Language => Kind switch { "XAML" => "XAML", "Build" => "text", _ => "C#" };

    #endregion Properties
}
