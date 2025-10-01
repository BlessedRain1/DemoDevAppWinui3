using System;

namespace App1.Models
{
    public sealed class ScoreEntry
    {
        public string Username { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public TimeSpan Elapsed { get; set; }
        public DateTimeOffset Date { get; set; }
        public Difficulty Difficulty { get; set; }
    }
}



