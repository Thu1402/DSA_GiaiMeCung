using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Text;

internal sealed class MazeTestCase
{
    public string Id { get; private set; }
    public string Description { get; private set; }
    public string[] Rows { get; private set; }
    public bool ExpectedReachable { get; private set; }
    public int ExpectedBfsSteps { get; private set; }

    public MazeTestCase(string id, string description, string[] rows, bool expectedReachable, int expectedBfsSteps)
    {
        Id = id;
        Description = description;
        Rows = rows;
        ExpectedReachable = expectedReachable;
        ExpectedBfsSteps = expectedBfsSteps;
    }
}

internal sealed class InputValidationTestCase
{
    public string Name { get; private set; }
    public string[] Rows { get; private set; }
    public bool ExpectedValid { get; private set; }

    public InputValidationTestCase(string name, string[] rows, bool expectedValid)
    {
        Name = name;
        Rows = rows;
        ExpectedValid = expectedValid;
    }
}

internal class Program
{
    // Mỗi thuật toán được chạy lặp để giảm ảnh hưởng của sai số khi đo một lần.
    private const int BenchmarkIterations = 1000;

    private static readonly MazeTestCase[] TestCases =
    {
        new MazeTestCase("TC01", "Đường thẳng đơn giản",
            new string[] { "#######", "#S...G#", "#######" }, true, 4),

        new MazeTestCase("TC02", "Nhiều đường đi thay thế",
            new string[] {
                "#########",
                "#S......#",
                "#.###.#G#",
                "#.....#.#",
                "#########"
            }, true, 7),

        new MazeTestCase("TC03", "Điểm bắt đầu bị cô lập, không có đường đi",
            new string[] {
                "#######",
                "#S#...#",
                "###.#G#",
                "#...#.#",
                "#######"
            }, false, -1),

        new MazeTestCase("TC04", "Mê cung có nhiều vật cản",
            new string[] {
                "#########",
                "#S..#..G#",
                "#.#.#.#.#",
                "#.#...#.#",
                "#...#...#",
                "#########"
            }, true, 10),

        new MazeTestCase("TC05", "Mê cung có nhiều ô trống",
            new string[] {
                "########",
                "#S.....#",
                "#.##.#G#",
                "#......#",
                "########"
            }, true, 6),

        new MazeTestCase("TC06", "Điểm bắt đầu và đích nằm cạnh nhau theo chiều ngang",
            new string[] { "####", "#SG#", "####" }, true, 1),

        new MazeTestCase("TC07", "Điểm bắt đầu và đích nằm cạnh nhau theo chiều dọc",
            new string[] { "#####", "##S##", "##G##", "#####" }, true, 1),

        new MazeTestCase("TC08", "Đường đi đến đích qua hành lang duy nhất",
            new string[] {
                "########",
                "#S.....#",
                "######.#",
                "#G.....#",
                "########"
            }, true, 12),

        new MazeTestCase("TC09", "Đường đi vòng quanh vật cản",
            new string[] {
                "########",
                "#S#...G#",
                "#.#.##.#",
                "#......#",
                "########"
            }, true, 9),

        new MazeTestCase("TC10", "Nhiều nhánh và ngõ cụt",
            new string[] {
                "#########",
                "#S..#...#",
                "#.#...#G#",
                "#...#...#",
                "#########"
            }, true, 9),

        new MazeTestCase("TC11", "Mê cung có kích thước lớn hơn",
            new string[] {
                "############",
                "#S.....#...#",
                "#.###..#.#G#",
                "#...#....#.#",
                "###.####...#",
                "#..........#",
                "############"
            }, true, 14),

        new MazeTestCase("TC12", "Không có lối ra khỏi khu vực điểm bắt đầu",
            new string[] {
                "########",
                "#S#....#",
                "###.##G#",
                "#......#",
                "########"
            }, false, -1),

        new MazeTestCase("TC13", "Hành lang ziczac",
            new string[] {
                "#########",
                "#S#.....#",
                "#.#.###.#",
                "#...#...#",
                "###.#.#G#",
                "#.....#.#",
                "#########"
            }, true, 13),

        new MazeTestCase("TC14", "Đường đi dài và có nhánh phụ",
            new string[] {
                "##########",
                "#S.......#",
                "#######..#",
                "#........#",
                "#.########",
                "#........#",
                "########G#"
            }, true, 24)
    };

    private static readonly InputValidationTestCase[] ValidationTestCases =
    {
        new InputValidationTestCase("Dữ liệu hợp lệ", new string[] { "#####", "#S.G#", "#####" }, true),
        new InputValidationTestCase("Mảng mê cung null", null, false),
        new InputValidationTestCase("Dòng đầu tiên null", new string[] { null, "S.G" }, false),
        new InputValidationTestCase("Mê cung rỗng", new string[0], false),
        new InputValidationTestCase("Dòng đầu tiên rỗng", new string[] { "", "S.G" }, false),
        new InputValidationTestCase("Có dòng null", new string[] { "#####", null, "#####" }, false),
        new InputValidationTestCase("Các dòng không cùng độ dài", new string[] { "#####", "#S.G#", "####" }, false),
        new InputValidationTestCase("Có ký tự không hợp lệ", new string[] { "#####", "#SxG#", "#####" }, false),
        new InputValidationTestCase("Thiếu điểm bắt đầu S", new string[] { "#####", "#..G#", "#####" }, false),
        new InputValidationTestCase("Thiếu điểm đích G", new string[] { "#####", "#S..#", "#####" }, false),
        new InputValidationTestCase("Có nhiều điểm bắt đầu S", new string[] { "#####", "#SSG#", "#####" }, false),
        new InputValidationTestCase("Có nhiều điểm đích G", new string[] { "#####", "#SGG#", "#####" }, false)
    };

    private static void Main()
    {
        Console.OutputEncoding = new UTF8Encoding(false);

        Console.WriteLine("============================================================");
        Console.WriteLine("          CHƯƠNG TRÌNH GIẢI MÊ CUNG BẰNG BFS VÀ DFS");
        Console.WriteLine("============================================================");
        Console.WriteLine("Thứ tự xét hướng: Lên -> Xuống -> Trái -> Phải");
        Console.WriteLine("Số lần đo trung bình mỗi thuật toán: " + BenchmarkIterations);

        int mazePassed = RunMazeTests();
        int validationPassed = RunInputValidationTests();

        int totalMazeTests = TestCases.Length;
        int totalValidationTests = ValidationTestCases.Length;
        int totalPassed = mazePassed + validationPassed;
        int totalTests = totalMazeTests + totalValidationTests;

        Console.WriteLine();
        Console.WriteLine("================ TỔNG KẾT KIỂM THỬ ================");
        Console.WriteLine("Kiểm thử thuật toán: " + mazePassed + "/" + totalMazeTests + " PASS");
        Console.WriteLine("Kiểm thử dữ liệu đầu vào: " + validationPassed + "/" + totalValidationTests + " PASS");
        Console.WriteLine("Tổng cộng: " + totalPassed + "/" + totalTests + " PASS");

        if (totalPassed == totalTests)
            Console.WriteLine("KẾT LUẬN: TẤT CẢ KIỂM THỬ ĐỀU ĐẠT.");
        else
            Console.WriteLine("KẾT LUẬN: CÓ KIỂM THỬ CHƯA ĐẠT, CẦN KIỂM TRA LẠI.");
    }

    private static int RunMazeTests()
    {
        int passed = 0;

        Console.WriteLine();
        Console.WriteLine("================ KIỂM THỬ 14 MÊ CUNG ================");

        foreach (MazeTestCase testCase in TestCases)
        {
            Console.WriteLine();
            Console.WriteLine("---------------- " + testCase.Id + " ----------------");
            Console.WriteLine("Mô tả: " + testCase.Description);

            try
            {
                Maze maze = new Maze(testCase.Rows);
                Console.WriteLine("Mê cung đầu vào:");
                maze.Print();

                SearchResult bfs = Solvers.BFS(maze);
                SearchResult dfs = Solvers.DFS(maze);

                bool bfsValid = ValidateResult(maze, bfs, testCase.ExpectedReachable, testCase.ExpectedBfsSteps);
                bool dfsValid = ValidateResult(maze, dfs, testCase.ExpectedReachable);
                bool algorithmsAgree = bfs.Found == dfs.Found;
                bool bfsIsNotLonger = !bfs.Found || !dfs.Found || bfs.Steps <= dfs.Steps;

                // Đo riêng thời gian tìm kiếm; không tính thời gian in mê cung và kết quả.
                double bfsAverageMs = MeasureAverageMilliseconds(
                    delegate { return Solvers.BFS(maze); }, BenchmarkIterations);
                double dfsAverageMs = MeasureAverageMilliseconds(
                    delegate { return Solvers.DFS(maze); }, BenchmarkIterations);

                PrintResult("BFS", bfs, bfsAverageMs);
                PrintResult("DFS", dfs, dfsAverageMs);

                bool testPassed = bfsValid && dfsValid && algorithmsAgree && bfsIsNotLonger;

                Console.WriteLine("Kiểm tra BFS: " + (bfsValid ? "PASS" : "FAIL"));
                Console.WriteLine("Kiểm tra DFS: " + (dfsValid ? "PASS" : "FAIL"));
                Console.WriteLine("Hai thuật toán thống nhất khả năng tìm đường: " + (algorithmsAgree ? "PASS" : "FAIL"));
                Console.WriteLine("Đường đi BFS không dài hơn DFS: " + (bfsIsNotLonger ? "PASS" : "FAIL"));
                Console.WriteLine("KẾT QUẢ " + testCase.Id + ": " + (testPassed ? "PASS" : "FAIL"));

                if (testPassed)
                    passed++;
            }
            catch (Exception ex)
            {
                Console.WriteLine("LỖI KHI CHẠY " + testCase.Id + ": " + ex.Message);
                Console.WriteLine("KẾT QUẢ " + testCase.Id + ": FAIL");
            }
        }

        return passed;
    }

    private static void PrintResult(string algorithmName, SearchResult result, double averageMs)
    {
        Console.WriteLine();
        Console.WriteLine(algorithmName + ":");
        Console.WriteLine("  Trạng thái: " + (result.Found ? "Tìm thấy đường đi" : "Không tìm thấy đường đi"));

        if (result.Found)
        {
            Console.WriteLine("  Số bước di chuyển: " + result.Steps);
            Console.WriteLine("  Đường đi: " + FormatPath(result.Path));
        }
        else
        {
            Console.WriteLine("  Số bước di chuyển: Không có");
            Console.WriteLine("  Đường đi: Không có");
        }

        Console.WriteLine("  Số ô đã phát hiện: " + result.VisitedCount);
        Console.WriteLine("  Số ô đã xử lý: " + result.ExpandedCount);
        Console.WriteLine("  Kích thước Queue/Stack lớn nhất: " + result.MaxFrontierSize);
        Console.WriteLine("  Thời gian trung bình: " + averageMs.ToString("F6", CultureInfo.InvariantCulture) + " ms/lần");
    }

    private static string FormatPath(IList<(int Row, int Col)> path)
    {
        var builder = new StringBuilder();

        for (int i = 0; i < path.Count; i++)
        {
            if (i > 0)
                builder.Append(" -> ");

            builder.Append("(");
            builder.Append(path[i].Row);
            builder.Append(",");
            builder.Append(path[i].Col);
            builder.Append(")");
        }

        return builder.ToString();
    }

    /// <summary>
    /// Kiểm tra trạng thái tìm thấy, điểm đầu/cuối, ô đi qua và tính liền kề của đường đi.
    /// </summary>
    private static bool ValidateResult(
        Maze maze,
        SearchResult result,
        bool expectedReachable,
        int expectedSteps = -2)
    {
        if (result == null || result.Found != expectedReachable)
            return false;

        if (result.VisitedCount < result.ExpandedCount || result.MaxFrontierSize < 1)
            return false;

        if (!result.Found)
            return result.Path.Count == 0 && result.Steps == -1
                && (expectedSteps == -2 || expectedSteps == -1);

        if (result.Path.Count == 0 || result.Path[0] != maze.Start || result.Path[result.Path.Count - 1] != maze.Goal)
            return false;

        var pathCells = new HashSet<(int Row, int Col)>();

        for (int i = 0; i < result.Path.Count; i++)
        {
            var cell = result.Path[i];

            if (!pathCells.Add(cell))
                return false;

            if (!maze.IsWalkable(cell.Row, cell.Col))
                return false;

            if (i > 0)
            {
                var previous = result.Path[i - 1];
                int distance = Math.Abs(cell.Row - previous.Row) + Math.Abs(cell.Col - previous.Col);

                if (distance != 1)
                    return false;
            }
        }

        if (result.Steps != result.Path.Count - 1)
            return false;

        return expectedSteps == -2 || result.Steps == expectedSteps;
    }

    private static double MeasureAverageMilliseconds(
        Func<SearchResult> search,
        int repetitions)
    {
        if (search == null)
            throw new ArgumentNullException(nameof(search));

        if (repetitions <= 0)
            throw new ArgumentOutOfRangeException(nameof(repetitions));

        // Một lượt làm nóng để giảm ảnh hưởng của lần gọi đầu tiên.
        search();

        Stopwatch stopwatch = Stopwatch.StartNew();

        for (int i = 0; i < repetitions; i++)
            search();

        stopwatch.Stop();
        return stopwatch.Elapsed.TotalMilliseconds / repetitions;
    }

    private static int RunInputValidationTests()
    {
        int passed = 0;

        Console.WriteLine();
        Console.WriteLine("============= KIỂM THỬ TÍNH HỢP LỆ ĐẦU VÀO =============");

        foreach (InputValidationTestCase testCase in ValidationTestCases)
        {
            bool accepted;

            try
            {
                new Maze(testCase.Rows);
                accepted = true;
            }
            catch (ArgumentException)
            {
                accepted = false;
            }

            bool testPassed = accepted == testCase.ExpectedValid;
            Console.WriteLine((testPassed ? "PASS" : "FAIL") + " - " + testCase.Name);

            if (testPassed)
                passed++;
        }

        return passed;
    }
}
