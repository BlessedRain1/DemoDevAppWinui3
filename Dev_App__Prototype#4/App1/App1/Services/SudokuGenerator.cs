using System;
using System.Linq;
using App1.Models;

namespace App1.Services
{
    public sealed class SudokuGenerator
    {
        private readonly Random _random = new Random();

        // Generates a complete Latin square of size n (n=2,3,4 for 2x2,3x3,4x4 blocks)
        // and removes some cells to create a puzzle. Simplified for prototype.
        public int[,] GeneratePuzzle(Difficulty difficulty)
        {
            int block = (int)difficulty; // 2,3,4
            int size = block * block;     // 4,9,16
            int[,] grid = GenerateComplete(size);

            int removals = difficulty switch
            {
                Difficulty.Easy => size * size / 3,
                Difficulty.Medium => size * size / 2,
                _ => (int)(size * size * 0.65)
            };

            RemoveCells(grid, removals);
            return grid;
        }

        private int[,] GenerateComplete(int size)
        {
            int[,] grid = new int[size, size];
            int root = (int)Math.Sqrt(size);
            for (int r = 0; r < size; r++)
            {
                for (int c = 0; c < size; c++)
                {
                    grid[r, c] = (r * root + r / root + c) % size + 1;
                }
            }
            // Shuffle rows and columns within bands/stacks for variety
            ShuffleRows(grid, root);
            ShuffleCols(grid, root);
            return grid;
        }

        private void ShuffleRows(int[,] grid, int root)
        {
            int size = grid.GetLength(0);
            for (int band = 0; band < root; band++)
            {
                int start = band * root;
                for (int i = 0; i < root; i++)
                {
                    int r1 = start + _random.Next(root);
                    int r2 = start + _random.Next(root);
                    if (r1 == r2) continue;
                    for (int c = 0; c < size; c++)
                    {
                        (grid[r1, c], grid[r2, c]) = (grid[r2, c], grid[r1, c]);
                    }
                }
            }
        }

        private void ShuffleCols(int[,] grid, int root)
        {
            int size = grid.GetLength(0);
            for (int stack = 0; stack < root; stack++)
            {
                int start = stack * root;
                for (int i = 0; i < root; i++)
                {
                    int c1 = start + _random.Next(root);
                    int c2 = start + _random.Next(root);
                    if (c1 == c2) continue;
                    for (int r = 0; r < size; r++)
                    {
                        (grid[r, c1], grid[r, c2]) = (grid[r, c2], grid[r, c1]);
                    }
                }
            }
        }

        private void RemoveCells(int[,] grid, int removals)
        {
            int size = grid.GetLength(0);
            int total = size * size;
            var indices = Enumerable.Range(0, total).OrderBy(_ => _random.Next()).Take(removals);
            foreach (int idx in indices)
            {
                int r = idx / size;
                int c = idx % size;
                grid[r, c] = 0;
            }
        }
    }
}



