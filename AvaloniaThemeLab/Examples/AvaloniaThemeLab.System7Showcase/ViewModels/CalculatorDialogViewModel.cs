using System;
using System.Globalization;
using System.Windows.Input;
using AngelSix.Mvvm;
using AngelSix.Themes.Default.Dialogs;

namespace AvaloniaThemeLab.System7Showcase.ViewModels;

/// <summary>ViewModel for the Classic Mac OS 4-function Calculator desk accessory.</summary>
public sealed partial class CalculatorDialogViewModel : DialogViewModel
{
    #region Fields

    private double _accumulator;
    private string? _pendingOperator;
    private bool _resetOnNextDigit = true;

    #endregion Fields

    #region Observable Properties

    [Observable] public partial string Display { get; set; } = "0";

    #endregion Observable Properties

    #region Commands

    public ICommand DigitCommand => Command<string>(AppendDigit);

    public ICommand OperatorCommand => Command<string>(ApplyOperator);

    public ICommand EqualsCommand => Command(Evaluate);

    public ICommand ClearCommand => Command(Clear);

    public ICommand NegateCommand => Command(Negate);

    #endregion Commands

    #region Constructors

    public CalculatorDialogViewModel()
    {
        Title = "Calculator";
    }

    #endregion Constructors

    #region Methods

    private void AppendDigit(string? digit)
    {
        if (string.IsNullOrEmpty(digit))
            return;

        if (Display == "Error")
            Clear();

        if (digit is "." or "decimal")
        {
            if (_resetOnNextDigit)
            {
                Display = "0.";
                _resetOnNextDigit = false;
            }
            else if (!Display.Contains('.', StringComparison.Ordinal))
            {
                Display += ".";
            }
            return;
        }

        if (_resetOnNextDigit || Display == "0")
        {
            Display = digit;
            _resetOnNextDigit = false;
        }
        else if (Display.Length < 12)
        {
            Display += digit;
        }
    }

    private void ApplyOperator(string? op)
    {
        if (string.IsNullOrEmpty(op) || Display == "Error")
            return;

        if (_pendingOperator is not null && !_resetOnNextDigit)
            Evaluate();

        if (double.TryParse(Display, NumberStyles.Float, CultureInfo.InvariantCulture, out var current))
            _accumulator = current;

        _pendingOperator = op;
        _resetOnNextDigit = true;
    }

    private void Evaluate()
    {
        if (_pendingOperator is null || Display == "Error")
            return;

        if (!double.TryParse(Display, NumberStyles.Float, CultureInfo.InvariantCulture, out var rhs))
            return;

        double? result = _pendingOperator switch
        {
            "+" => _accumulator + rhs,
            "-" => _accumulator - rhs,
            "*" => _accumulator * rhs,
            "/" => rhs == 0 ? null : _accumulator / rhs,
            _ => rhs
        };

        if (result is null || double.IsNaN(result.Value) || double.IsInfinity(result.Value))
        {
            Display = "Error";
            _accumulator = 0;
            _pendingOperator = null;
            _resetOnNextDigit = true;
            return;
        }

        _accumulator = result.Value;
        Display = _accumulator.ToString("G10", CultureInfo.InvariantCulture);
        _pendingOperator = null;
        _resetOnNextDigit = true;
    }

    private void Clear()
    {
        _accumulator = 0;
        _pendingOperator = null;
        _resetOnNextDigit = true;
        Display = "0";
    }

    private void Negate()
    {
        if (Display == "Error")
            return;

        if (double.TryParse(Display, NumberStyles.Float, CultureInfo.InvariantCulture, out var current) && current != 0)
            Display = (-current).ToString("G10", CultureInfo.InvariantCulture);
    }

    #endregion Methods
}
