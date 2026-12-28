# AngelSix.Themes.System7

A Classic Mac OS (System 7) 1-bit high-contrast monochrome Avalonia 12 theme derived from [AngelSix.Themes.Default](https://www.nuget.org/packages/AngelSix.Themes.Default) and built on [AngelSix.ThemeEngine](https://www.nuget.org/packages/AngelSix.ThemeEngine).

## Highlights

- **Values-first monochrome palette**: Pure white paper and black ink in light mode with a matching inverted dark mode, zero hover zoom, and instant 1-bit state transitions.
- **Authentic System 7 controls**:
  - Push buttons with rounded-pill 1px borders, inverted black-fill pressed state, and double-outlined default primary buttons (`IsDefault="True"`).
  - Crisp square checkboxes with diagonal `X` marks and monochrome radio buttons.
  - Sharp 0px-radius text inputs, list boxes with inverted black selection, dropdowns (`ComboBox`) with hard offset shadows, classic checkered scrollbars with square arrow buttons, full-width classic menu bar and dropdown menus, tabs, and progress bars.
- **Reusable System 7 chrome widgets**:
  - `System7TitleBar`: pinstripe active title bar with square close box, centered title cutout, and optional zoom box.
  - `System7WindowFrame`: classic window frame with hard offset drop shadow, title bar, optional Finder details bar, and content area.
  - `System7AlertDialog`: classic double-bordered Macintosh modal alert dialog with icon, message, and action buttons.
  - `System7DesktopBackdrop`: classic 50% stipple desktop pattern.

## Use it

In `App.axaml`, include `System7Theme`:

```xml
<Application.Styles>
    <sys7:System7Theme />
</Application.Styles>
```
