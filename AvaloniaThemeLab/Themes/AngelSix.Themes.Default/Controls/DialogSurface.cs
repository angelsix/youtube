using System;
using System.Collections.Generic;
using AngelSix.ThemeEngine;
using AngelSix.Themes.Default.Dialogs;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;

namespace AngelSix.Themes.Default;

/// <summary>Theme-skinnable chrome surface for dialogs and floating draggable, resizable windows hosted inside a <see cref="DialogHost"/>.</summary>
public sealed partial class DialogSurface : ContentControl
{
    #region Fields

    private Control? _headerDragPart;
    private Button? _closeButton;
    private Button? _minimizeButton;
    private Button? _maximizeButton;
    private readonly List<(Control Part, DialogResizeEdge Edge)> _resizeParts = [];
    private Point _dragOrigin;
    private bool _dragging;
    private bool _resizing;
    private DialogResizeEdge _activeResizeEdge;

    #endregion Fields

    #region Events

    public event Action? CloseRequested;
    public event Action? MinimizeRequested;
    public event Action? MaximizeRequested;
    public event Action? Activated;
    public event Action<Vector>? DragDelta;
    public event Action<Vector, DialogResizeEdge>? ResizeDelta;

    #endregion Events

    #region Properties

    [Styled(Default = "")]
    public partial string Header { get; set; }

    [Styled(Default = true)]
    public partial bool ShowCloseButton { get; set; }

    [Styled(Default = false)]
    public partial bool ShowMinimizeButton { get; set; }

    [Styled(Default = false)]
    public partial bool ShowMaximizeButton { get; set; }

    [Styled(Default = true)]
    public partial bool IsDraggable { get; set; }

    [Styled(Default = true)]
    public partial bool IsResizable { get; set; }

    [Styled(Default = true)]
    public partial bool IsActive { get; set; }

    [Styled(Default = false)]
    public partial bool IsMaximized { get; set; }

    [Styled(Default = null)]
    public partial string? IconKey { get; set; }

    #endregion Properties

    #region Methods

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        DetachParts();
        base.OnApplyTemplate(e);

        _headerDragPart = e.NameScope.Find<Control>("PART_HeaderBar");
        _closeButton = e.NameScope.Find<Button>("PART_CloseButton");
        _minimizeButton = e.NameScope.Find<Button>("PART_MinimizeButton");
        _maximizeButton = e.NameScope.Find<Button>("PART_MaximizeButton");

        if (_headerDragPart is not null)
        {
            _headerDragPart.PointerPressed += OnHeaderPointerPressed;
            _headerDragPart.PointerMoved += OnHeaderPointerMoved;
            _headerDragPart.PointerReleased += OnHeaderPointerReleased;
        }

        if (_closeButton is not null)
            _closeButton.Click += OnCloseClicked;

        if (_minimizeButton is not null)
            _minimizeButton.Click += OnMinimizeClicked;

        if (_maximizeButton is not null)
            _maximizeButton.Click += OnMaximizeClicked;

        AttachResizePart(e.NameScope, "PART_ResizeGrip", DialogResizeEdge.BottomRight, StandardCursorType.BottomRightCorner);
        AttachResizePart(e.NameScope, "PART_ResizeRight", DialogResizeEdge.Right, StandardCursorType.SizeWestEast);
        AttachResizePart(e.NameScope, "PART_ResizeBottom", DialogResizeEdge.Bottom, StandardCursorType.SizeNorthSouth);
        AttachResizePart(e.NameScope, "PART_ResizeLeft", DialogResizeEdge.Left, StandardCursorType.SizeWestEast);
        AttachResizePart(e.NameScope, "PART_ResizeTop", DialogResizeEdge.Top, StandardCursorType.SizeNorthSouth);
        AttachResizePart(e.NameScope, "PART_ResizeTopLeft", DialogResizeEdge.TopLeft, StandardCursorType.TopLeftCorner);
        AttachResizePart(e.NameScope, "PART_ResizeTopRight", DialogResizeEdge.TopRight, StandardCursorType.TopRightCorner);
        AttachResizePart(e.NameScope, "PART_ResizeBottomLeft", DialogResizeEdge.BottomLeft, StandardCursorType.BottomLeftCorner);
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        Activated?.Invoke();
    }

    private void DetachParts()
    {
        if (_headerDragPart is not null)
        {
            _headerDragPart.PointerPressed -= OnHeaderPointerPressed;
            _headerDragPart.PointerMoved -= OnHeaderPointerMoved;
            _headerDragPart.PointerReleased -= OnHeaderPointerReleased;
        }

        if (_closeButton is not null)
            _closeButton.Click -= OnCloseClicked;

        if (_minimizeButton is not null)
            _minimizeButton.Click -= OnMinimizeClicked;

        if (_maximizeButton is not null)
            _maximizeButton.Click -= OnMaximizeClicked;

        foreach (var (part, _) in _resizeParts)
        {
            part.PointerPressed -= OnResizePointerPressed;
            part.PointerMoved -= OnResizePointerMoved;
            part.PointerReleased -= OnResizePointerReleased;
        }

        _resizeParts.Clear();
    }

    private void AttachResizePart(INameScope scope, string name, DialogResizeEdge edge, StandardCursorType cursor)
    {
        var part = scope.Find<Control>(name);
        if (part is null)
            return;

        part.Cursor = new Cursor(cursor);
        part.PointerPressed += OnResizePointerPressed;
        part.PointerMoved += OnResizePointerMoved;
        part.PointerReleased += OnResizePointerReleased;
        _resizeParts.Add((part, edge));
    }

    private void OnCloseClicked(object? sender, Avalonia.Interactivity.RoutedEventArgs e) =>
        CloseRequested?.Invoke();

    private void OnMinimizeClicked(object? sender, Avalonia.Interactivity.RoutedEventArgs e) =>
        MinimizeRequested?.Invoke();

    private void OnMaximizeClicked(object? sender, Avalonia.Interactivity.RoutedEventArgs e) =>
        MaximizeRequested?.Invoke();

    private void OnHeaderPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        Activated?.Invoke();
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            return;

        if (e.ClickCount >= 2 && ShowMaximizeButton)
        {
            MaximizeRequested?.Invoke();
            e.Handled = true;
            return;
        }

        if (!IsDraggable || IsMaximized)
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

    private void OnResizePointerPressed(object? sender, PointerPressedEventArgs e)
    {
        Activated?.Invoke();
        if (!IsResizable || IsMaximized || sender is not Control part)
            return;

        DialogResizeEdge? resolvedEdge = null;
        foreach (var (registeredPart, candidateEdge) in _resizeParts)
        {
            if (ReferenceEquals(registeredPart, part))
            {
                resolvedEdge = candidateEdge;
                break;
            }
        }

        if (resolvedEdge is null || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            return;

        _resizing = true;
        _activeResizeEdge = resolvedEdge.Value;
        _dragOrigin = e.GetPosition(Parent as Visual);
        e.Pointer.Capture(part);
        e.Handled = true;
    }

    private void OnResizePointerMoved(object? sender, PointerEventArgs e)
    {
        if (!_resizing)
            return;

        var current = e.GetPosition(Parent as Visual);
        var delta = current - _dragOrigin;
        _dragOrigin = current;
        ResizeDelta?.Invoke(delta, _activeResizeEdge);
        e.Handled = true;
    }

    private void OnResizePointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (!_resizing)
            return;

        _resizing = false;
        e.Pointer.Capture(null);
        e.Handled = true;
    }

    #endregion Methods
}
