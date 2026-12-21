using Avalonia.Controls;
using Avalonia.Controls.Templates;
using AvaloniaThemeLab.Documentation.Pages;
using AvaloniaThemeLab.Documentation.ViewModels;

namespace AvaloniaThemeLab.Documentation;

/// <summary>Maps each documentation page ViewModel to its dedicated page view (AOT- and WebAssembly-safe).</summary>
public sealed class ViewLocator : IDataTemplate
{
    #region Methods

    public Control? Build(object? param) => param switch
    {
        HomeViewModel => new HomePage(),
        AccentsViewModel => new AccentsPage(),
        HowItWorksViewModel => new HowItWorksPage(),
        CompactXamlViewModel => new CompactXamlPage(),
        SnippetsViewModel => new SnippetsPage(),
        ExamplesViewModel => new ExamplesPage(),
        KnowledgeViewModel => new KnowledgePage(),
        GlossaryViewModel => new GlossaryPage(),
        ChangelogViewModel => new ChangelogPage(),
        null => null,
        _ => new TextBlock { Text = $"No view registered for {param.GetType().Name}" }
    };

    public bool Match(object? data) => data is PageViewModel;

    #endregion Methods
}
