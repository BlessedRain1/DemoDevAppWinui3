using System;
using System.Text.Json;
using Windows.Storage;

namespace App1.Services
{
    public sealed class LocalPersistence
    {
        private const string PuzzleKey = "DailyPuzzle";
        private const string ScoresKey = "Scores";

        public void SaveDailyPuzzle(DateTimeOffset date, int[,] grid)
        {
            var settings = ApplicationData.Current.LocalSettings;
            string key = $"{PuzzleKey}_{date:yyyyMMdd}";
            settings.Values[key] = SerializeGrid(grid);
        }

        public int[,]? LoadDailyPuzzle(DateTimeOffset date)
        {
            var settings = ApplicationData.Current.LocalSettings;
            string key = $"{PuzzleKey}_{date:yyyyMMdd}";
            if (settings.Values.TryGetValue(key, out object value) && value is string s)
            {
                return DeserializeGrid(s);
            }
            return null;
        }

        private static string SerializeGrid(int[,] grid)
        {
            int rows = grid.GetLength(0);
            int cols = grid.GetLength(1);
            int[] flat = new int[rows * cols];
            int k = 0;
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    flat[k++] = grid[r, c];
                }
            }
            return JsonSerializer.Serialize(new { Rows = rows, Cols = cols, Data = flat });
        }

        private static int[,]? DeserializeGrid(string json)
        {
            try
            {
                using var doc = JsonDocument.Parse(json);
                int rows = doc.RootElement.GetProperty("Rows").GetInt32();
                int cols = doc.RootElement.GetProperty("Cols").GetInt32();
                var data = doc.RootElement.GetProperty("Data").EnumerateArray();
                int[,] grid = new int[rows, cols];
                int k = 0;
                foreach (var el in data)
                {
                    int r = k / cols;
                    int c = k % cols;
                    grid[r, c] = el.GetInt32();
                    k++;
                }
                return grid;
            }
            catch
            {
                return null;
            }
        }
    }
}


