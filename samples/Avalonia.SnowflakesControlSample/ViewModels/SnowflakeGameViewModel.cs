using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using Avalonia.SnowflakesControlSample.Models;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Avalonia.SnowflakesControlSample.ViewModels;

/// <summary>
/// The view model that controls the snowflake game.
/// </summary>
public partial class SnowflakeGameViewModel : ViewModelBase
{
    private readonly DispatcherTimer _gameTimer;
    private readonly Stopwatch _stopwatch = new();

    public SnowflakeGameViewModel()
    {
        // Update the game progress every 100 ms.
        _gameTimer = new DispatcherTimer(TimeSpan.FromMilliseconds(100), DispatcherPriority.Background, OnGameTimerTick);
    }

    private void OnGameTimerTick(object? sender, EventArgs e)
    {
        OnPropertyChanged(nameof(MillisecondsRemaining));

        // When time is up, stop the timer and the stopwatch.
        if (MillisecondsRemaining <= 0)
        {
            _gameTimer.Stop();
            _stopwatch.Stop();
            IsGameRunning = false;
        }
    }

    /// <summary>
    /// Gets the snowflakes currently on screen.
    /// </summary>
    public ObservableCollection<Snowflake> Snowflakes { get; } = new();

    /// <summary>
    /// Gets or sets whether the game is running.
    /// </summary>
    [ObservableProperty]
    private bool _isGameRunning;

    /// <summary>
    /// Gets or sets the player's score.
    /// </summary>
    [ObservableProperty]
    private int _score;

    /// <summary>
    /// Gets or sets the total game duration.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(GameDurationMilliseconds))]
    private TimeSpan _gameDuration = TimeSpan.Zero;

    /// <summary>
    /// Gets the remaining time in milliseconds.
    /// </summary>
    public double MillisecondsRemaining => (GameDuration - _stopwatch.Elapsed).TotalMilliseconds;

    /// <summary>
    /// Gets the total game duration in milliseconds.
    /// </summary>
    public double GameDurationMilliseconds => GameDuration.TotalMilliseconds;

    /// <summary>
    /// Starts a new game.
    /// </summary>
    [RelayCommand]
    private void StartGame()
    {
        Snowflakes.Clear();
        Score = 0;

        for (var i = 0; i < 200; i++)
        {
            Snowflakes.Add(new Snowflake(
                Random.Shared.NextDouble(),
                Random.Shared.NextDouble(),
                Random.Shared.NextDouble() * 5 + 2,
                Random.Shared.NextDouble() / 5 + 0.1));
        }

        GameDuration = TimeSpan.FromMinutes(1);
        IsGameRunning = true;

        _stopwatch.Restart();
        _gameTimer.Start();
    }
}