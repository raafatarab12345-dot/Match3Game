using System.Collections.Generic;
using UnityEngine;

public static class MatchDetector
{
    public class Match
    {
        public List<Piece> pieces = new List<Piece>();
        public MatchDirection direction;
        public PieceType type;
        public bool IsSpecial => pieces.Count >= 4;
    }

    public enum MatchDirection { Horizontal, Vertical }

    public static List<Match> FindAllMatches(Piece[,] grid, int width, int height)
    {
        var matches = new List<Match>();
        var visited = new bool[width, height];

        for (int y = 0; y < height; y++)
        {
            int x = 0;
            while (x < width)
            {
                if (grid[x, y] == null || !grid[x, y].Type.IsNormal()) { x++; continue; }
                int startX = x;
                PieceType type = grid[x, y].Type;
                while (x < width && grid[x, y] != null && grid[x, y].Type == type) x++;
                int len = x - startX;
                if (len >= 3)
                {
                    var match = new Match { type = type, direction = MatchDirection.Horizontal };
                    for (int i = startX; i < x; i++)
                    {
                        match.pieces.Add(grid[i, y]);
                        visited[i, y] = true;
                    }
                    matches.Add(match);
                }
            }
        }

        for (int x = 0; x < width; x++)
        {
            int y = 0;
            while (y < height)
            {
                if (grid[x, y] == null || !grid[x, y].Type.IsNormal()) { y++; continue; }
                int startY = y;
                PieceType type = grid[x, y].Type;
                while (y < height && grid[x, y] != null && grid[x, y].Type == type) y++;
                int len = y - startY;
                if (len >= 3)
                {
                    var match = new Match { type = type, direction = MatchDirection.Vertical };
                    for (int i = startY; i < y; i++)
                    {
                        if (!visited[x, i]) match.pieces.Add(grid[x, i]);
                        visited[x, i] = true;
                    }
                    if (match.pieces.Count >= 3)
                        matches.Add(match);
                }
            }
        }

        MergeIntersections(matches, grid, width, height);
        return matches;
    }

    static void MergeIntersections(List<Match> matches, Piece[,] grid, int width, int height)
    {
        for (int i = 0; i < matches.Count; i++)
        for (int j = i + 1; j < matches.Count; j++)
        {
            var common = matches[i].pieces.Find(p => matches[j].pieces.Contains(p));
            if (common != null)
            {
                foreach (var p in matches[j].pieces)
                    if (!matches[i].pieces.Contains(p))
                        matches[i].pieces.Add(p);
                matches.RemoveAt(j);
                j--;
            }
        }
    }

    public static bool HasValidMove(Piece[,] grid, int width, int height)
    {
        for (int x = 0; x < width; x++)
        for (int y = 0; y < height; y++)
        {
            if (grid[x, y] == null) continue;
            if (x + 1 < width && grid[x + 1, y] != null)
                if (TestSwap(grid, width, height, x, y, x + 1, y)) return true;
            if (y + 1 < height && grid[x, y + 1] != null)
                if (TestSwap(grid, width, height, x, y, x, y + 1)) return true;
        }
        return false;
    }

    static bool TestSwap(Piece[,] grid, int w, int h, int x1, int y1, int x2, int y2)
    {
        var temp = grid[x1, y1];
        grid[x1, y1] = grid[x2, y2];
        grid[x2, y2] = temp;
        bool hasMatch = FindAllMatches(grid, w, h).Count > 0;
        grid[x2, y2] = grid[x1, y1];
        grid[x1, y1] = temp;
        return hasMatch;
    }
}