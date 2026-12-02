using System;
using System.Collections.Generic;
using System.Diagnostics;

class Program
{
    private static readonly string[][] TestCases =
    {
        // TC01: Duong thang
        new string[] { "#######", "#S...G#", "#######" },

        // TC02: Nhieu duong di
        new string[] {
            "#########",
            "#S......#",
            "#.###.#G#",
            "#.....#.#",
            "#########"
        },

        // TC03: Khong co duong di
        new string[] {
            "#######",
            "#S#...#",
            "###.#G#",
            "#...#.#",
            "#######"
        },

        // TC04: Nhieu vat can
        new string[] {
            "#########",
            "#S..#..G#",
            "#.#.#.#.#",
            "#.#...#.#",
            "#...#...#",
            "#########"
        },

        // TC05: Me cung rong
        new string[] {
            "########",
            "#S.....#",
            "#.##.#G#",
            "#......#",
            "########"
        },

        // TC06: S va G ke nhau
        new string[] { "####", "#SG#", "####" },

        // TC07: S bi chan
        new string[] { "#####", "##S##", "##G##", "#####" },

        // TC08: Chi co mot loi vao dich
        new string[] {
            "########",
            "#S.....#",
            "######.#",
            "#G.....#",
            "########"
        },

        // TC09: Duong di quanh vat can
        new string[] {
            "########",
            "#S#...G#",
            "#.#.##.#",
            "#......#",
            "########"
        },

        // TC10: Nhieu nhanh va ngo cut
        new string[] {
            "#########",
            "#S..#...#",
            "#.#...#G#",
            "#...#...#",
            "#########"
        },

        // TC11: Me cung lon hon
        new string[] {
            "############",
            "#S.....#...#",
            "#.###..#.#G#",
            "#...#....#.#",
            "###.####...#",
            "#..........#",
            "############"
        },

        // TC12: Khong co loi ra khoi khu vuc bat dau
        new string[] {
            "########",
            "#S#....#",
            "###.##G#",
            "#......#",
            "########"
        },

        // TC13: Hanh lang ziczac
        new string[] {
            "#########",
            "#S#.....#",
            "#.#.###.#",
            "#...#...#",
            "###.#.#G#",
            "#.....#.#",
            "#########"
        },

        // TC14: Duong di dai, co nhanh phu
        new string[] {
            "##########",
            "#S.......#",
            "#######..#",
            "#........#",
            "#.########",
            "#........#",
            "########G#"
        }
    };

    static void PrintResult(string name, SearchResult result)
    {
        Console.WriteLine(name);

        if (result.Path.Count == 0)
        {
            Console.WriteLine("  Khong tim thay duong di.");
        }
        else
        {
            Console.WriteLine("  So buoc: " + result.Steps);
            Console.Write("  Duong di: ");

            for (int i = 0; i < result.Path.Count; i++)
            {
                var p = result.Path[i];
                Console.Write("(" + p.Row + "," + p.Col + ")");

                if (i < result.Path.Count - 1)
                    Console.Write(" -> ");
            }

            Console.WriteLine();
        }

        Console.WriteLine("  So o da tham: " + result.VisitedCount);
    }

    static void Main()
    {
        for (int i = 0; i < TestCases.Length; i++)
        {
            Console.WriteLine("\n========== TC" + (i + 1).ToString("D2") + " ==========");

            Maze maze = new Maze(TestCases[i]);
            maze.Print();

            Stopwatch watch = Stopwatch.StartNew();
            SearchResult bfs = Solvers.BFS(maze);
            watch.Stop();
            long bfsTime = watch.ElapsedTicks;

            watch.Restart();
            SearchResult dfs = Solvers.DFS(maze);
            watch.Stop();
            long dfsTime = watch.ElapsedTicks;

            PrintResult("BFS", bfs);
            Console.WriteLine("  Thoi gian (ticks): " + bfsTime);

            PrintResult("DFS", dfs);
            Console.WriteLine("  Thoi gian (ticks): " + dfsTime);

            if (bfs.Path.Count > 0 && dfs.Path.Count > 0)
                Console.WriteLine("  So sanh: " +
                    (bfs.Steps <= dfs.Steps
                    ? "BFS tim duong di khong dai hon DFS."
                    : "Can kiem tra lai ket qua BFS."));
            else if (bfs.Path.Count == 0 && dfs.Path.Count == 0)
                Console.WriteLine("  So sanh: Ca hai khong tim thay duong di.");
            else
                Console.WriteLine("  So sanh: Hai thuat toan cho ket qua khac nhau.");

            Console.WriteLine();
        }
    }
}
