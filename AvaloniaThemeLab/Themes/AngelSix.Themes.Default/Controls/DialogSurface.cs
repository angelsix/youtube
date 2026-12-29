using System;
using AngelSix.ThemeEngine;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;

namespace AngelSix.Themes.Default;

/// <summary>Theme-skinnable chrome surface for dialogs and floating draggable windows hosted inside a <see cref="DialogHost"/>.</summary>
public sealed partial class DialogSurface : ContentControl
{
    #region Fields

    private Control? _headerDragPart;
    private Button? _closeButton;
    private Point _dragOrigin;
    private bool _dragging;

    #endregion Fields

    #region Events

    public event Action? CloseRequested;
    public event Action? Activated;
    public event Action<Vector>? DragDelta;

    #endregion Events

    #region Properties

    [Styled(Default = "")]
    public partial string Header { get; set; }

    [Styled(Default = true)]
    public partial bool ShowCloseButton { get; set; }

    [Styled(Default = true)]
    public partial bool IsDraggable { get; set; }

    [Styled(Default = true)]
    public partial bool IsActive { get; set; }

    #endregion Properties

    #region Methods

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (_headerDragPart is not null)
        {
            _headerDragPart.PointerPressed -= OnHeaderPointerPressed;
            _headerDragPart.PointerMoved -= OnHeaderPointerMoved;
            _headerDragPart.PointerReleased -= OnHeaderPointerReleased;
        }

        if (_closeButton is not null)
            _closeButton.Click -= OnCloseClicked;

        base.OnApplyTemplate(e);

        _headerDragPart = e.NameScope.Find<Control>("PART_HeaderBar");
        _closeButton = e.NameScope.Find<Button>("PART_CloseButton");

        if (_headerDragPart is not null)
        {
            _headerDragPart.PointerPressed += OnHeaderPointerPressed;
            _headerDragPart.PointerMoved += OnHeaderPointerMoved;
            _headerDragPart.PointerReleased += OnHeaderPointerReleased;
        }

        if (_closeButton is not null)
            _closeButton.Click += OnCloseClicked;
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        Activated?.Invoke();
    }

    private void OnCloseClicked(object? sender, Avalonia.Interactivity.RoutedEventArgs e) =>
        CloseRequested?.Invoke();

    private void OnHeaderPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        Activated?.Invoke();
        if (!IsDraggable || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            return;

        _dragging = true;
        _dragOrigin = e.GetPosition(Parent as Visual);
        e.Pointer.Capture(_headerDragPart);
        e.Handled = true;
    }

    private void OnHeaderPointerMoved(object? sender, PointerEventArgs e)
    {
        if (!_dragging)
            return;

        var current = e.GetPosition(Parent as Visual);
        var delta = current - _dragOrigin;
        _dragOrigin = current;
        DragDelta?.Invoke(delta);
    }

    private void OnHeaderPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (!_dragging)
            return;

        _dragging = false;
        e.Pointer.Capture(null);
        e.Handled = true;
    }

    #endregion Methods
}
