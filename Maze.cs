using System;
using System.Collections.Generic;

public class Maze
{
    public char[,] Grid { get; }
    public int Rows { get; }
    public int Cols { get; }
    public (int Row, int Col) Start { get; }
    public (int Row, int Col) Goal { get; }

    public Maze(string[] lines)
    {
        if (lines == null || lines.Length == 0)
            throw new ArgumentException("Me cung khong duoc rong.");

        Rows = lines.Length;
        Cols = lines[0].Length;

        if (Cols == 0)
            throw new ArgumentException("Dong me cung khong duoc rong.");

        Grid = new char[Rows, Cols];
        var starts = new List<(int, int)>();
        var goals = new List<(int, int)>();

        for (int r = 0; r < Rows; r++)
        {
            if (lines[r].Length != Cols)
                throw new ArgumentException("Cac dong me cung phai co cung do dai.");

            for (int c = 0; c < Cols; c++)
            {
                char value = lines[r][c];

                if (value != '#' && value != '.' && value != 'S' && value != 'G')
                    throw new ArgumentException("Ky tu khong hop le trong me cung.");

                Grid[r, c] = value;

                if (value == 'S') starts.Add((r, c));
                if (value == 'G') goals.Add((r, c));
            }
        }

        if (starts.Count != 1 || goals.Count != 1)
            throw new ArgumentException("Me cung phai co dung mot S va mot G.");

        Start = starts[0];
        Goal = goals[0];
    }

    public bool IsWalkable(int row, int col)
    {
        return row >= 0 && row < Rows &&
               col >= 0 && col < Cols &&
               Grid[row, col] != '#';
    }

    public void Print(List<(int Row, int Col)> path = null)
    {
        char[,] display = (char[,])Grid.Clone();

        if (path != null)
        {
            foreach (var cell in path)
            {
                if (cell != Start && cell != Goal)
                    display[cell.Row, cell.Col] = '*';
            }
        }

        for (int r = 0; r < Rows; r++)
        {
            for (int c = 0; c < Cols; c++)
                Console.Write(display[r, c]);
            Console.WriteLine();
        }
    }
}
