using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using App1.Models;
using App1.Services;

namespace App1.Views
{
    public sealed partial class GamePage : Page
    {
        private readonly SudokuGenerator _generator = new SudokuGenerator();
        private readonly LeaderboardService _leaderboard = new LeaderboardService();
        private DispatcherTimer _timer = new DispatcherTimer();
        private DateTimeOffset _start;
        private Difficulty _difficulty = Difficulty.Easy;
        private int[,]? _puzzle;
        private readonly LocalPersistence _persistence = new LocalPersistence();

        public GamePage()
        {
            InitializeComponent();
            DifficultySelector.SelectedIndex = 0;
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += (_, __) => UpdateTimer();
            RefreshLeaderboard();
            Board.Completed += (_, __) => CompleteGame();

            // Load today's puzzle if exists
            var today = DateTimeOffset.Now.Date;
            var saved = _persistence.LoadDailyPuzzle(today);
            if (saved != null)
            {
                _puzzle = saved;
                Board.Cells = _puzzle;
            }
        }

        private void OnDifficultyChanged(object sender, SelectionChangedEventArgs e)
        {
            _difficulty = DifficultySelector.SelectedIndex switch
            {
                0 => Difficulty.Easy,
                1 => Difficulty.Medium,
                _ => Difficulty.Hard
            };
            AppState.Current.SelectedDifficulty = _difficulty;
        }

        private void OnStartClick(object sender, RoutedEventArgs e)
        {
            _puzzle = _generator.GeneratePuzzle(_difficulty);
            Board.Cells = _puzzle;
            _start = DateTimeOffset.Now;
            _timer.Start();

            _persistence.SaveDailyPuzzle(DateTimeOffset.Now.Date, _puzzle);
        }

        private void UpdateTimer()
        {
            var elapsed = DateTimeOffset.Now - _start;
            TimerText.Text = new DateTime(elapsed.Ticks).ToString("mm:ss");
        }

        // RenderBoard removed in favor of SudokuBoard control

        // Prototype completion handler; in a full app, validate board and call when solved
        private void CompleteGame()
        {
            _timer.Stop();
            var user = AppState.Current.CurrentUser;
            if (user == null) return;
            var elapsed = DateTimeOffset.Now - _start;
            _leaderboard.AddScore(new ScoreEntry
            {
                Username = user.Username,
                Department = user.Department,
                Elapsed = elapsed,
                Date = DateTimeOffset.Now,
                Difficulty = _difficulty
            });
            RefreshLeaderboard();
        }

        private void RefreshLeaderboard()
        {
            var list = _leaderboard.GetDailyTop(DateTimeOffset.Now);
            LeaderboardList.ItemsSource = list;
        }
    }
}



