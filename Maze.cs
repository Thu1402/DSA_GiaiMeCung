using System;
using System.Collections.Generic;

/// <summary>
/// Lưu trữ và kiểm tra dữ liệu của mê cung dạng lưới hai chiều.
/// Ký hiệu: # là tường, . là ô trống, S là điểm bắt đầu, G là điểm đích.
/// </summary>
public sealed class Maze
{
    private readonly char[,] _grid;

    public int Rows { get; }
    public int Cols { get; }
    public (int Row, int Col) Start { get; }
    public (int Row, int Col) Goal { get; }

    public Maze(string[] lines)
    {
        if (lines == null)
            throw new ArgumentNullException(nameof(lines), "Dữ liệu mê cung không được null.");

        if (lines.Length == 0)
            throw new ArgumentException("Mê cung không được rỗng.", nameof(lines));

        if (lines[0] == null)
            throw new ArgumentException("Dòng đầu tiên của mê cung không được null.", nameof(lines));

        Rows = lines.Length;
        Cols = lines[0].Length;

        if (Cols == 0)
            throw new ArgumentException("Mỗi dòng mê cung phải có ít nhất một ký tự.", nameof(lines));

        _grid = new char[Rows, Cols];
        var starts = new List<(int Row, int Col)>();
        var goals = new List<(int Row, int Col)>();

        for (int r = 0; r < Rows; r++)
        {
            if (lines[r] == null)
                throw new ArgumentException("Dòng mê cung không được null.", nameof(lines));

            if (lines[r].Length != Cols)
                throw new ArgumentException("Tất cả các dòng mê cung phải có cùng số cột.", nameof(lines));

            for (int c = 0; c < Cols; c++)
            {
                char value = lines[r][c];

                if (value != '#' && value != '.' && value != 'S' && value != 'G')
                {
                    throw new ArgumentException(
                        "Mê cung chứa ký tự không hợp lệ: '" + value + "'.",
                        nameof(lines));
                }

                _grid[r, c] = value;

                if (value == 'S')
                    starts.Add((r, c));
                else if (value == 'G')
                    goals.Add((r, c));
            }
        }

        if (starts.Count != 1)
            throw new ArgumentException("Mê cung phải có đúng một điểm bắt đầu S.", nameof(lines));

        if (goals.Count != 1)
            throw new ArgumentException("Mê cung phải có đúng một điểm đích G.", nameof(lines));

        Start = starts[0];
        Goal = goals[0];
    }

    /// <summary>Kiểm tra tọa độ có nằm trong phạm vi ma trận hay không.</summary>
    public bool IsInside(int row, int col)
    {
        return row >= 0 && row < Rows && col >= 0 && col < Cols;
    }

    /// <summary>Kiểm tra một ô có thể đi qua hay không.</summary>
    public bool IsWalkable(int row, int col)
    {
        return IsInside(row, col) && _grid[row, col] != '#';
    }

    /// <summary>Lấy ký tự tại một ô; ném ngoại lệ nếu tọa độ nằm ngoài mê cung.</summary>
    public char GetCell(int row, int col)
    {
        if (row < 0 || row >= Rows)
            throw new ArgumentOutOfRangeException(nameof(row));

        if (col < 0 || col >= Cols)
            throw new ArgumentOutOfRangeException(nameof(col));

        return _grid[row, col];
    }

    /// <summary>
    /// In mê cung. Nếu truyền đường đi, các ô thuộc đường đi sẽ được hiển thị bằng '*'.
    /// Dữ liệu gốc trong _grid không bị thay đổi.
    /// </summary>
    public void Print(IList<(int Row, int Col)> path = null)
    {
        char[,] display = (char[,])_grid.Clone();

        if (path != null)
        {
            foreach (var cell in path)
            {
                if (!IsWalkable(cell.Row, cell.Col))
                    continue;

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
