using AngelSix.ThemeEngine;
using AngelSix.Themes.Default;
using AngelSix.Themes.Pencil;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Avalonia.VisualTree;
using AvaloniaThemeLab.Documentation.Models;
using AvaloniaThemeLab.Documentation.Services;
using AvaloniaThemeLab.Documentation.ViewModels;
using Xunit;

namespace AvaloniaThemeLab.Tests;

[Trait("Tier", "Unit")]
public sealed class DocumentationTests
{
    #region Methods

    [AvaloniaFact]
    public void Accent_table_colours_attributes_and_identifiers_but_preserves_prose()
    {
        var model = new AccentsViewModel();
        var table = new KeyValueTable { ItemsSource = model.DerivedLayers };
        var window = new Window { Content = table, Width = 900, Height = 600 };
        try
        {
            window.Show();
            var first = table.GetVisualDescendants().OfType<InlineCodeText>().First();
            var runs = first.Inlines!.OfType<Run>().ToArray();
            Assert.Equal(model.DerivedLayers[0].Value, string.Concat(runs.Select(run => run.Text)));
            var palette = TestTheme.Current.Syntax;
            Assert.Equal(palette.Keyword, Assert.IsAssignableFrom<ISolidColorBrush>(runs[0].Foreground).Color);
            Assert.NotEqual(runs[0].Foreground, runs[1].Foreground);
            var token = runs.Single(run => run.Text == "HueAware");
            Assert.Equal(palette.Identifier, Assert.IsAssignableFrom<ISolidColorBrush>(token.Foreground).Color);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Ramp_tooltip_follows_the_actual_fill()
    {
        var stop = new RampStop { Background = Brushes.Red };
        Assert.Equal("#FF0000", ToolTip.GetTip(stop));
        stop.Background = Brushes.Blue;
        Assert.Equal("#0000FF", ToolTip.GetTip(stop));
        stop.Background = null;
        Assert.Null(ToolTip.GetTip(stop));
    }

    [AvaloniaFact]
    public void Accent_hover_changes_paint_without_reflow_and_current_link_stays_clear()
    {
        var card = new AccentCard { Body = "Hover" };
        var link = new Button { Content = "Active" };
        ButtonFace.SetKind(link, ButtonRole.Current);
        var window = new Window { Width = 360, Height = 260, Content = new StackPanel { Children = { card, link } } };
        try
        {
            window.Show();
            var surface = card.GetVisualDescendants().OfType<Border>().Single(border => CardSurface.GetKind(border) == CardKind.Accent);
            surface.Transitions = null;
            var before = surface.Bounds;
            var fill = surface.Background;
            window.MouseMove(surface.TranslatePoint(new Rect(before.Size).Center, window)!.Value);
            window.UpdateLayout();
            Assert.NotEqual(fill, surface.Background);
            Assert.True(surface.RenderTransform!.Value.M11 > 1);
            Assert.Equal(before, surface.Bounds);
            window.MouseMove(link.TranslatePoint(new Rect(link.Bounds.Size).Center, window)!.Value);
            window.UpdateLayout();
            Assert.True(link.IsPointerOver);
            Assert.Equal(fill, surface.Background);
            Assert.Equal(0, Assert.IsAssignableFrom<ISolidColorBrush>(link.Background).Color.A);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Glossary_search_ranks_exact_matches_and_opens_the_corresponding_lesson()
    {
        var navigation = new NavigationService();
        var examples = CreateTour(navigation);
        var glossary = new GlossaryViewModel(examples, navigation);
        var routes = new List<string>();
        navigation.Navigated += routes.Add;
        glossary.SearchQuery = " colorRAMP ";
        Assert.Equal("[ColorRamp]", glossary.Selected?.Term);
        glossary.SearchQuery = "colour ramp";
        Assert.Equal("[ColorRamp]", glossary.Selected?.Term);
        glossary.OpenLessonCommand.Execute(null);
        Assert.Equal("Ramp", examples.Lesson.Preview);
        Assert.Equal("examples", Assert.Single(routes));
        glossary.SearchQuery = "impossible-lookup-947";
        Assert.False(glossary.HasResults);
        glossary.OpenLessonCommand.Execute(null);
        Assert.Single(routes);
        glossary.ClearCommand.Execute(null);
        Assert.True(glossary.HasResults);
        glossary.SelectedKind = "Widgets";
        Assert.Contains(glossary.FilteredEntries, item => item.Term == "GuideCard");
        Assert.DoesNotContain(glossary.FilteredEntries, item => item.Term == "TextBox");
    }

    [AvaloniaFact]
    public void Guided_catalogue_switches_chapters_and_keeps_drafts()
    {
        var examples = CreateTour(new NavigationService());
        examples.DraftTitle = "  Blue sky  ";
        examples.SaveDraftCommand.Execute(null);
        Assert.Equal("Blue sky", examples.Drafts[0]);
        Assert.False(examples.Editing);
        examples.SaveDraftCommand.Execute(null);
        Assert.Single(examples.Drafts, title => title == "Blue sky");
        examples.Query = "slider";
        Assert.Equal("Slider", examples.Lesson.Name);
        Assert.Contains("<Slider", examples.Lesson.Code);
        examples.ClearSearchCommand.Execute(null);
        Assert.False(examples.Searching);
        Assert.Equal("Forms", examples.Section);
        Assert.Equal("Slider", examples.Lesson.Name);
        examples.ChapterCommand.Execute("Widget workshop");
        Assert.Equal("AccentCard", examples.Lesson.Name);
        examples.NextCommand.Execute(null);
        Assert.Equal("AccentSwatchGrid", examples.Lesson.Name);
        examples.RestartCommand.Execute(null);
        Assert.Equal("Blue sky", examples.Drafts[0]);
        Assert.False(examples.CanGoBack);
    }

    private static ExamplesViewModel CreateTour(NavigationService navigation) =>
        new(new ThemeSettingsViewModel(ThemeContext.Resolver!(), new PencilTheme(), TestTheme.Current),
            new HomeViewModel(navigation), new AccentsViewModel());

    #endregion Methods
}
