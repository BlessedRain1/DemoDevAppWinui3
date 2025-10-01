using App1.Models;

namespace App1.Services
{
    public sealed class AppState
    {
        private static readonly AppState _instance = new AppState();
        public static AppState Current => _instance;

        private AppState() {}

        public User? CurrentUser { get; set; }
        public Difficulty SelectedDifficulty { get; set; } = Difficulty.Easy;
    }
}



