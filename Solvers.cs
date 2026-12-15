using System;
using System.Collections.Generic;

/// <summary>
/// Kết quả của một lần tìm kiếm.
/// VisitedCount: số ô đã được phát hiện và đánh dấu visited.
/// ExpandedCount: số ô đã được lấy ra để xét/duyệt.
/// MaxFrontierSize: kích thước lớn nhất của Queue (BFS) hoặc Stack khung duyệt (DFS).
/// </summary>
public sealed class SearchResult
{
    public List<(int Row, int Col)> Path { get; private set; }

    public bool Found
    {
        get { return Path.Count > 0; }
    }

    public int VisitedCount { get; internal set; }
    public int ExpandedCount { get; internal set; }
    public int MaxFrontierSize { get; internal set; }

    public int Steps
    {
        get { return Found ? Path.Count - 1 : -1; }
    }

    public SearchResult()
    {
        Path = new List<(int Row, int Col)>();
    }

    internal void SetPath(List<(int Row, int Col)> path)
    {
        Path = path ?? new List<(int Row, int Col)>();
    }
}

public static class Solvers
{
    // Quy ước thứ tự xét láng giềng: lên, xuống, trái, phải.
    private static readonly (int Row, int Col)[] Directions =
    {
        (-1, 0),
        (1, 0),
        (0, -1),
        (0, 1)
    };

    /// <summary>
    /// Breadth-First Search: duyệt theo từng lớp khoảng cách bằng Queue FIFO.
    /// Với mê cung không trọng số, BFS tìm được đường đi có số bước ít nhất.
    /// </summary>
    public static SearchResult BFS(Maze maze)
    {
        if (maze == null)
            throw new ArgumentNullException(nameof(maze));

        bool[,] visited = new bool[maze.Rows, maze.Cols];
        var parent = new Dictionary<(int Row, int Col), (int Row, int Col)>();
        var queue = new Queue<(int Row, int Col)>();
        var result = new SearchResult();

        queue.Enqueue(maze.Start);
        visited[maze.Start.Row, maze.Start.Col] = true;
        result.VisitedCount = 1;
        result.MaxFrontierSize = 1;

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            result.ExpandedCount++;

            if (current == maze.Goal)
                break;

            foreach (var direction in Directions)
            {
                int nextRow = current.Row + direction.Row;
                int nextCol = current.Col + direction.Col;

                if (maze.IsWalkable(nextRow, nextCol) && !visited[nextRow, nextCol])
                {
                    // Đánh dấu ngay khi đưa vào Queue để một ô chỉ được thêm một lần.
                    visited[nextRow, nextCol] = true;
                    parent[(nextRow, nextCol)] = current;
                    queue.Enqueue((nextRow, nextCol));
                    result.VisitedCount++;

                    if (queue.Count > result.MaxFrontierSize)
                        result.MaxFrontierSize = queue.Count;
                }
            }
        }

        BuildPath(result, parent, maze.Start, maze.Goal);
        return result;
    }

    /// <summary>
    /// Depth-First Search dạng lặp.
    /// Mỗi phần tử Stack lưu cả ô hiện tại và hướng kế tiếp cần xét.
    /// Cách này mô phỏng việc đệ quy đi sâu một nhánh trước khi quay lui,
    /// thay vì đánh dấu đồng thời tất cả ô kề ngay khi vừa gặp một ô.
    /// </summary>
    public static SearchResult DFS(Maze maze)
    {
        if (maze == null)
            throw new ArgumentNullException(nameof(maze));

        bool[,] visited = new bool[maze.Rows, maze.Cols];
        var parent = new Dictionary<(int Row, int Col), (int Row, int Col)>();
        var stack = new Stack<DfsFrame>();
        var result = new SearchResult();

        visited[maze.Start.Row, maze.Start.Col] = true;
        result.VisitedCount = 1;
        stack.Push(new DfsFrame(maze.Start.Row, maze.Start.Col, 0));
        result.MaxFrontierSize = 1;

        while (stack.Count > 0)
        {
            DfsFrame frame = stack.Pop();

            // Một khung có NextDirection == 0 vừa được đi vào lần đầu.
            if (frame.NextDirection == 0)
            {
                result.ExpandedCount++;

                if (frame.Row == maze.Goal.Row && frame.Col == maze.Goal.Col)
                    break;
            }

            // Đã xét đủ bốn hướng: loại khung hiện tại để quay lui.
            if (frame.NextDirection >= Directions.Length)
                continue;

            var direction = Directions[frame.NextDirection];
            frame.NextDirection++;

            // Đưa khung hiện tại trở lại Stack để tiếp tục từ hướng kế tiếp sau khi quay lui.
            stack.Push(frame);

            int nextRow = frame.Row + direction.Row;
            int nextCol = frame.Col + direction.Col;

            if (maze.IsWalkable(nextRow, nextCol) && !visited[nextRow, nextCol])
            {
                visited[nextRow, nextCol] = true;
                parent[(nextRow, nextCol)] = (frame.Row, frame.Col);
                result.VisitedCount++;

                // Đi sâu ngay vào ô mới trước khi xét hướng tiếp theo của ô cha.
                stack.Push(new DfsFrame(nextRow, nextCol, 0));

                if (stack.Count > result.MaxFrontierSize)
                    result.MaxFrontierSize = stack.Count;
            }
        }

        BuildPath(result, parent, maze.Start, maze.Goal);
        return result;
    }

    /// <summary>Khung duyệt giúp DFS lặp mô phỏng đúng quá trình quay lui của đệ quy.</summary>
    private struct DfsFrame
    {
        public int Row;
        public int Col;
        public int NextDirection;

        public DfsFrame(int row, int col, int nextDirection)
        {
            Row = row;
            Col = col;
            NextDirection = nextDirection;
        }
    }

    /// <summary>
    /// Truy vết từ đích về điểm bắt đầu bằng Dictionary parent,
    /// sau đó đảo ngược để thu được đường đi theo chiều S đến G.
    /// </summary>
    private static void BuildPath(
        SearchResult result,
        Dictionary<(int Row, int Col), (int Row, int Col)> parent,
        (int Row, int Col) start,
        (int Row, int Col) goal)
    {
        if (start != goal && !parent.ContainsKey(goal))
            return;

        var reversePath = new List<(int Row, int Col)>();
        var current = goal;
        reversePath.Add(current);

        while (current != start)
        {
            (int Row, int Col) previous;

            // Kiểm tra an toàn để tránh lỗi nếu dữ liệu parent không đầy đủ.
            if (!parent.TryGetValue(current, out previous))
                return;

            current = previous;
            reversePath.Add(current);

            // Một đường đi hợp lệ không thể có nhiều ô hơn số ô đã ghi nhận trong parent + 1.
            if (reversePath.Count > parent.Count + 1)
                return;
        }

        reversePath.Reverse();
        result.SetPath(reversePath);
    }
}
