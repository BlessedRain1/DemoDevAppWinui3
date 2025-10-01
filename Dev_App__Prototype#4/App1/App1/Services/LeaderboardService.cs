using System;
using System.Collections.Generic;
using System.Linq;
using App1.Models;

namespace App1.Services
{
    public sealed class LeaderboardService
    {
        private readonly List<ScoreEntry> _scores = new List<ScoreEntry>();

        public void AddScore(ScoreEntry entry)
        {
            _scores.Add(entry);
        }

        public IReadOnlyList<ScoreEntry> GetDailyTop(DateTimeOffset date)
        {
            var day = date.Date;
            return _scores
                .Where(s => s.Date.Date == day)
                .OrderBy(s => s.Elapsed)
                .Take(10)
                .ToList();
        }

        public IReadOnlyList<(string Username, int Points)> GetWeeklyPoints(DateTimeOffset weekStart)
        {
            DateTimeOffset start = StartOfWeek(weekStart);
            DateTimeOffset end = start.AddDays(7);
            var byDay = _scores
                .Where(s => s.Date >= start && s.Date < end)
                .GroupBy(s => s.Date.Date)
                .ToList();

            var pointsByUser = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            foreach (var dayGroup in byDay)
            {
                var ranking = dayGroup.OrderBy(s => s.Elapsed).Take(4).ToList();
                var points = new[] { 10, 6, 3, 1 };
                for (int i = 0; i < ranking.Count; i++)
                {
                    string key = ranking[i].Username;
                    if (!pointsByUser.ContainsKey(key)) pointsByUser[key] = 0;
                    pointsByUser[key] += points[i];
                }
            }

            return pointsByUser.OrderByDescending(p => p.Value).Select(p => (p.Key, p.Value)).ToList();
        }

        public string GetBestPlayerByDepartment(DateTimeOffset weekStart, string department)
        {
            DateTimeOffset start = StartOfWeek(weekStart);
            DateTimeOffset end = start.AddDays(7);

            var byDay = _scores
                .Where(s => s.Date >= start && s.Date < end && s.Department.Equals(department, StringComparison.OrdinalIgnoreCase))
                .GroupBy(s => s.Date.Date)
                .ToList();

            var pointsByUser = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (var dayGroup in byDay)
            {
                var ranking = dayGroup.OrderBy(s => s.Elapsed).Take(4).ToList();
                var points = new[] { 10, 6, 3, 1 };
                for (int i = 0; i < ranking.Count; i++)
                {
                    string key = ranking[i].Username;
                    if (!pointsByUser.ContainsKey(key)) pointsByUser[key] = 0;
                    pointsByUser[key] += points[i];
                }
            }

            return pointsByUser.OrderByDescending(p => p.Value).Select(p => p.Key).FirstOrDefault() ?? string.Empty;
        }

        private static DateTimeOffset StartOfWeek(DateTimeOffset date)
        {
            int diff = (7 + (int)date.DayOfWeek - (int)DayOfWeek.Monday) % 7;
            return date.Date.AddDays(-diff);
        }
    }
}



