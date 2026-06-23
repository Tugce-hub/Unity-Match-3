using System.Collections.Generic;
using MatchThree.Core;

namespace MatchThree.Gameplay
{
    // Board mantığından bağımsız, sadece bir TileType matrisi üzerinde çalışan
    // saf bir kural sınıfı. Unity'ye bağımlı olmadığı için unit test yazmak kolay.
    public static class MatchFinder
    {
        public static HashSet<(int row, int col)> FindMatches(TileType?[,] board)
        {
            int rows = board.GetLength(0);
            int cols = board.GetLength(1);
            var matched = new HashSet<(int, int)>();

            // Yatay kontrol
            for (int r = 0; r < rows; r++)
            {
                int runLength = 1;
                for (int c = 1; c <= cols; c++)
                {
                    bool sameAsPrevious = c < cols && board[r, c] != null && board[r, c] == board[r, c - 1];

                    if (sameAsPrevious)
                    {
                        runLength++;
                    }
                    else
                    {
                        if (runLength >= 3)
                        {
                            for (int k = c - runLength; k < c; k++)
                                matched.Add((r, k));
                        }
                        runLength = 1;
                    }
                }
            }

            // Dikey kontrol
            for (int c = 0; c < cols; c++)
            {
                int runLength = 1;
                for (int r = 1; r <= rows; r++)
                {
                    bool sameAsPrevious = r < rows && board[r, c] != null && board[r, c] == board[r - 1, c];

                    if (sameAsPrevious)
                    {
                        runLength++;
                    }
                    else
                    {
                        if (runLength >= 3)
                        {
                            for (int k = r - runLength; k < r; k++)
                                matched.Add((k, c));
                        }
                        runLength = 1;
                    }
                }
            }

            return matched;
        }

        public static bool HasMatchAt(TileType?[,] board, int row, int col)
        {
            var matches = FindMatches(board);
            return matches.Contains((row, col));
        }
    }
}
