using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using AngelSix.Mvvm;
using AngelSix.Themes.Win98;
using Avalonia.Media;
using Avalonia.Threading;

namespace AvaloniaThemeLab.Win98Showcase.ViewModels;

/// <summary>Single cell on the playable 9x9 Windows 98 Minesweeper board.</summary>
public sealed partial class MineCellViewModel : ViewModelBase
{
    #region Fields

    private static readonly IBrush[] classicNumberBrushes =
    [
        Brushes.Transparent,
        new SolidColorBrush(Color.Parse("#0000FF")), // 1: classic blue
        new SolidColorBrush(Color.Parse("#008000")), // 2: classic green
        new SolidColorBrush(Color.Parse("#FF0000")), // 3: classic red
        new SolidColorBrush(Color.Parse("#000080")), // 4: classic navy
        new SolidColorBrush(Color.Parse("#800000")), // 5: classic maroon
        new SolidColorBrush(Color.Parse("#008080")), // 6: classic teal
        new SolidColorBrush(Color.Parse("#000000")), // 7: classic black
        new SolidColorBrush(Color.Parse("#808080"))  // 8: classic grey
    ];

    private readonly MinesweeperViewModel _board;

    #endregion Fields

    #region Properties

    public int Row { get; }

    public int Col { get; }

    public bool IsMine { get; internal set; }

    public bool ShowFlag => !IsRevealed && IsFlagged;

    public bool ShowMine => IsRevealed && IsMine;

    public bool ShowNumber => IsRevealed && !IsMine && AdjacentMines > 0;

    public string NumberText => ShowNumber ? AdjacentMines.ToString() : string.Empty;

    public IBrush NumberForeground => AdjacentMines is >= 1 and <= 8 ? classicNumberBrushes[AdjacentMines] : Brushes.Black;

    public bool IsUnrevealed => !IsRevealed;

    #endregion Properties

    #region Observable Properties

    [Observable]
    public partial bool IsRevealed { get; set; }

    [Observable]
    public partial bool IsFlagged { get; set; }

    [Observable]
    public partial bool IsExploded { get; set; }

    [Observable]
    public partial int AdjacentMines { get; set; }

    #endregion Observable Properties

    #region Commands

    public ICommand ClickCommand => Command(() => _board.HandleCellLeftClick(this));

    public ICommand RightClickCommand => Command(() => _board.ToggleFlag(this));

    #endregion Commands

    #region Constructors

    public MineCellViewModel(MinesweeperViewModel board, int row, int col)
    {
        _board = board;
        Row = row;
        Col = col;
    }

    #endregion Constructors

    #region Methods

    internal void ResetCell()
    {
        IsMine = false;
        IsRevealed = false;
        IsFlagged = false;
        IsExploded = false;
        AdjacentMines = 0;
        NotifyVisualFlags();
    }

    partial void OnIsRevealedChanged(bool value) => NotifyVisualFlags();

    partial void OnIsFlaggedChanged(bool value) => NotifyVisualFlags();

    partial void OnAdjacentMinesChanged(int value) => NotifyVisualFlags();

    private void NotifyVisualFlags()
    {
        OnPropertyChanged(nameof(ShowFlag));
        OnPropertyChanged(nameof(ShowMine));
        OnPropertyChanged(nameof(ShowNumber));
        OnPropertyChanged(nameof(NumberText));
        OnPropertyChanged(nameof(NumberForeground));
        OnPropertyChanged(nameof(IsUnrevealed));
    }

    #endregion Methods
}

/// <summary>Playable classic Windows 98 Minesweeper (9x9 grid, 10 mines, flood-fill reveal, right-click flag, LED counters, smiley reset).</summary>
public sealed partial class MinesweeperViewModel : Win98AppDialogViewModel
{
    #region Fields

    public const int GridSize = 9;
    public const int DefaultMineCount = 10;

    private readonly List<MineCellViewModel> _cells = [];
    private readonly DispatcherTimer _timer;
    private bool _minesPlaced;
    private int _totalMines = DefaultMineCount;

    #endregion Fields

    #region Properties

    public IReadOnlyList<MineCellViewModel> Cells => _cells;

    public string MineCounterDisplay => Math.Clamp(RemainingMines, -99, 999).ToString("000");

    public string TimerDisplay => Math.Clamp(ElapsedSeconds, 0, 999).ToString("000");

    public string FlagModeLabel => FlagMode ? "Mode: Flag" : "Mode: Dig";

    #endregion Properties

    #region Observable Properties

    [Observable]
    public partial int RemainingMines { get; set; } = DefaultMineCount;

    [Observable]
    public partial int ElapsedSeconds { get; set; }

    [Observable]
    public partial string SmileyFace { get; set; } = ":)";

    [Observable]
    public partial bool IsGameOver { get; set; }

    [Observable]
    public partial bool IsWon { get; set; }

    [Observable]
    public partial bool FlagMode { get; set; }

    [Observable]
    public partial string StatusText { get; set; } = "Ready · 10 mines";

    #endregion Observable Properties

    #region Commands

    public ICommand ResetGameCommand => Command(ResetGame);

    public ICommand ToggleFlagModeCommand => Command(() => FlagMode = !FlagMode);

    public ICommand CloseGameCommand => Command(Close);

    #endregion Commands

    #region Constructors

    public MinesweeperViewModel()
    {
        Title = "Minesweeper";
        IconKey = nameof(Win98Icons.Win98Mine);

        for (var r = 0; r < GridSize; r++)
        {
            for (var c = 0; c < GridSize; c++)
                _cells.Add(new MineCellViewModel(this, r, c));
        }

        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _timer.Tick += (_, _) => TickSecond();
    }

    #endregion Constructors

    #region Methods

    public void ResetGame()
    {
        _timer.Stop();
        _minesPlaced = false;
        _totalMines = DefaultMineCount;
        foreach (var cell in _cells)
            cell.ResetCell();

        RemainingMines = _totalMines;
        ElapsedSeconds = 0;
        SmileyFace = ":)";
        IsGameOver = false;
        IsWon = false;
        StatusText = "Ready · 10 mines";
    }

    /// <summary>Configures deterministic mine coordinates for repeatable unit tests.</summary>
    public void ConfigureFixedMines(IEnumerable<(int Row, int Col)> minePositions)
    {
        ResetGame();
        var count = 0;
        foreach (var (row, col) in minePositions)
        {
            var cell = GetCell(row, col);
            if (cell is not null && !cell.IsMine)
            {
                cell.IsMine = true;
                count++;
            }
        }

        _totalMines = count;
        RemainingMines = count;
        _minesPlaced = true;
        ComputeAdjacentCounts();
    }

    public MineCellViewModel? GetCell(int row, int col) =>
        row is >= 0 and < GridSize && col is >= 0 and < GridSize
            ? _cells[row * GridSize + col]
            : null;

    public void HandleCellLeftClick(MineCellViewModel cell)
    {
        if (FlagMode)
        {
            ToggleFlag(cell);
            return;
        }

        RevealCell(cell);
    }

    public void RevealCell(MineCellViewModel cell)
    {
        if (IsGameOver || cell.IsRevealed || cell.IsFlagged)
            return;

        if (!_minesPlaced)
            PlaceRandomMines(excludeRow: cell.Row, excludeCol: cell.Col);

        if (!_timer.IsEnabled && !IsGameOver)
            _timer.Start();

        SmileyFace = ":O";

        if (cell.IsMine)
        {
            cell.IsExploded = true;
            cell.IsRevealed = true;
            foreach (var other in _cells.Where(c => c.IsMine))
                other.IsRevealed = true;
            IsGameOver = true;
            IsWon = false;
            SmileyFace = "X(";
            StatusText = "Boom! Click the smiley to play again.";
            _timer.Stop();
            return;
        }

        FloodReveal(cell);
        CheckWinCondition();
    }

    public void ToggleFlag(MineCellViewModel cell)
    {
        if (IsGameOver || cell.IsRevealed)
            return;

        cell.IsFlagged = !cell.IsFlagged;
        RemainingMines = _totalMines - _cells.Count(c => c.IsFlagged);
    }

    public void TickSecond()
    {
        if (!IsGameOver && ElapsedSeconds < 999)
            ElapsedSeconds++;
    }

    public override Task<bool> CanCloseAsync()
    {
        _timer.Stop();
        return Task.FromResult(true);
    }

    partial void OnRemainingMinesChanged(int value) => OnPropertyChanged(nameof(MineCounterDisplay));

    partial void OnElapsedSecondsChanged(int value) => OnPropertyChanged(nameof(TimerDisplay));

    partial void OnFlagModeChanged(bool value) => OnPropertyChanged(nameof(FlagModeLabel));

    private void PlaceRandomMines(int excludeRow, int excludeCol)
    {
        var candidates = _cells
            .Where(c => c.Row != excludeRow || c.Col != excludeCol)
            .OrderBy(_ => Random.Shared.Next())
            .Take(_totalMines)
            .ToList();

        foreach (var mine in candidates)
            mine.IsMine = true;

        _minesPlaced = true;
        ComputeAdjacentCounts();
    }

    private void ComputeAdjacentCounts()
    {
        foreach (var cell in _cells)
        {
            if (cell.IsMine)
            {
                cell.AdjacentMines = 0;
                continue;
            }

            var count = 0;
            foreach (var neighbor in GetNeighbors(cell.Row, cell.Col))
            {
                if (neighbor.IsMine)
                    count++;
            }

            cell.AdjacentMines = count;
        }
    }

    private void FloodReveal(MineCellViewModel start)
    {
        var queue = new Queue<MineCellViewModel>();
        queue.Enqueue(start);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            if (current.IsRevealed || current.IsFlagged || current.IsMine)
                continue;

            current.IsRevealed = true;
            if (current.AdjacentMines != 0)
                continue;

            foreach (var neighbor in GetNeighbors(current.Row, current.Col))
            {
                if (!neighbor.IsRevealed && !neighbor.IsFlagged && !neighbor.IsMine)
                    queue.Enqueue(neighbor);
            }
        }
    }

    private void CheckWinCondition()
    {
        var unrevealedSafe = _cells.Count(c => !c.IsMine && !c.IsRevealed);
        if (unrevealedSafe == 0)
        {
            IsGameOver = true;
            IsWon = true;
            SmileyFace = "B)";
            RemainingMines = 0;
            foreach (var mine in _cells.Where(c => c.IsMine))
                mine.IsFlagged = true;
            StatusText = "You cleared the minefield!";
            _timer.Stop();
            return;
        }

        SmileyFace = ":)";
        StatusText = $"{unrevealedSafe} safe tile(s) remaining.";
    }

    private IEnumerable<MineCellViewModel> GetNeighbors(int row, int col)
    {
        for (var dr = -1; dr <= 1; dr++)
        {
            for (var dc = -1; dc <= 1; dc++)
            {
                if (dr == 0 && dc == 0)
                    continue;
                var cell = GetCell(row + dr, col + dc);
                if (cell is not null)
                    yield return cell;
            }
        }
    }

    #endregion Methods
}
