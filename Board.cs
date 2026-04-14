using System;
using System.Collections.Generic;

public class Board
{
    private char[,] grid = new char[8, 8];

    private int[] dx = { -1, -1, -1, 0, 0, 1, 1, 1 };
    private int[] dy = { -1, 0, 1, -1, 1, -1, 0, 1 };

    public Board()
    {
        for (int i = 0; i < 8; i++)
            for (int j = 0; j < 8; j++)
                grid[i, j] = '.';

        grid[3, 3] = 'O';
        grid[3, 4] = 'X';
        grid[4, 3] = 'X';
        grid[4, 4] = 'O';
    }

    public void Print()
    {
        Console.Write("  ");
        for (int i = 0; i < 8; i++)
            Console.Write(i + " ");
        Console.WriteLine();

        for (int i = 0; i < 8; i++)
        {
            Console.Write(i + " ");
            for (int j = 0; j < 8; j++)
                Console.Write(grid[i, j] + " ");
            Console.WriteLine();
        }
    }

    public bool MakeMove(int x, int y, char player)
    {
        if (!IsValidMove(x, y, player))
            return false;

        grid[x, y] = player;

        char opponent = player == 'X' ? 'O' : 'X';

        for (int d = 0; d < 8; d++)
        {
            int nx = x + dx[d];
            int ny = y + dy[d];

            var flip = new List<(int, int)>();

            while (InBounds(nx, ny) && grid[nx, ny] == opponent)
            {
                flip.Add((nx, ny));
                nx += dx[d];
                ny += dy[d];
            }

            if (InBounds(nx, ny) && grid[nx, ny] == player)
            {
                foreach (var f in flip)
                    grid[f.Item1, f.Item2] = player;
            }
        }

        return true;
    }

    public bool IsValidMove(int x, int y, char player)
    {
        if (!InBounds(x, y) || grid[x, y] != '.')
            return false;

        char opponent = player == 'X' ? 'O' : 'X';

        for (int d = 0; d < 8; d++)
        {
            int nx = x + dx[d];
            int ny = y + dy[d];

            bool found = false;

            while (InBounds(nx, ny) && grid[nx, ny] == opponent)
            {
                found = true;
                nx += dx[d];
                ny += dy[d];
            }

            if (found && InBounds(nx, ny) && grid[nx, ny] == player)
                return true;
        }

        return false;
    }

    public List<(int, int)> GetValidMoves(char player)
    {
        var list = new List<(int, int)>();

        for (int i = 0; i < 8; i++)
            for (int j = 0; j < 8; j++)
                if (IsValidMove(i, j, player))
                    list.Add((i, j));

        return list;
    }

    public bool HasAnyValidMove(char player)
        => GetValidMoves(player).Count > 0;

    public (int, int) GetScore()
    {
        int x = 0, o = 0;

        foreach (var c in grid)
        {
            if (c == 'X') x++;
            if (c == 'O') o++;
        }

        return (x, o);
    }

    public bool IsGameOver()
        => !HasAnyValidMove('X') && !HasAnyValidMove('O');

    public Board Clone()
    {
        Board b = new Board();

        for (int i = 0; i < 8; i++)
            for (int j = 0; j < 8; j++)
                b.grid[i, j] = this.grid[i, j];

        return b;
    }

    private bool InBounds(int x, int y)
        => x >= 0 && x < 8 && y >= 0 && y < 8;
}