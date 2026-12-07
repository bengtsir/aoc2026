using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aoc2026
{
    internal class Day6
    {
        public void Part1()
        {
            var data = File.ReadAllLines(@"data\day6.txt");

            var values = data.Select(line => line.Split([',','-']).Select(v => Convert.ToInt32(v)).ToArray()).ToArray();

            var conn = new Dictionary<int, List<int>>();

            for (int r = 0; r < values.Length; r++)
            {
                int point = values[r][0];
                if (!conn.ContainsKey(point))
                {
                    conn[point] = new List<int>();
                }

                for (int c = 1; c < values[r].Length; c++)
                {
                    if (!conn[point].Any(v => v == values[r][c]))
                    {
                        conn[point].Add(values[r][c]);
                    }
                    if (!conn.ContainsKey(values[r][c]))
                    {
                        conn[values[r][c]] = new List<int>();
                    }
                    if (!conn[values[r][c]].Any(v => v == point))
                    {
                        conn[values[r][c]].Add(point);
                    }
                }
            }

            // Count corners
            Console.WriteLine($"Number of corners: {conn.Count(v => v.Value.Count == 2)}");

            // Count edges
            Console.WriteLine($"Number of edges: {conn.Count(v => v.Value.Count == 3)}");

            // Count inner
            Console.WriteLine($"Number of inner: {conn.Count(v => v.Value.Count == 4)}");

            // Count invalid
            Console.WriteLine($"Number of invalid: {conn.Count(v => v.Value.Count < 2 || v.Value.Count > 4)}");

            // Remove outermost layer
            while (conn.Count > 1)
            {
                var outer = conn.Where(v => v.Value.Count < 4).Select(v => v.Key).ToList();
                foreach (var point in outer)
                {
                    foreach (var neighbor in conn[point])
                    {
                        conn[neighbor].Remove(point);
                    }
                    conn.Remove(point);
                }

                // Count corners
                Console.WriteLine($"Number of corners: {conn.Count(v => v.Value.Count == 2)}");

                // Count edges
                Console.WriteLine($"Number of edges: {conn.Count(v => v.Value.Count == 3)}");

                // Count inner
                Console.WriteLine($"Number of inner: {conn.Count(v => v.Value.Count == 4)}");

                // Count invalid
                Console.WriteLine($"Number of invalid: {conn.Count(v => v.Value.Count < 2 || v.Value.Count > 4)}");

            }


            Console.WriteLine($"Answer is {conn.First().Key}");
        }


        public void Part2()
        {
            var data = File.ReadAllLines(@"data\day6.txt");

            var values = data.Select(line => line.Split([',', '-']).Select(v => Convert.ToInt32(v)).ToArray()).ToArray();

            var conn = new Dictionary<int, List<int>>();

            for (int r = 0; r < values.Length; r++)
            {
                int point = values[r][0];
                if (!conn.ContainsKey(point))
                {
                    conn[point] = new List<int>();
                }

                for (int c = 1; c < values[r].Length; c++)
                {
                    if (!conn[point].Any(v => v == values[r][c]))
                    {
                        conn[point].Add(values[r][c]);
                    }
                    if (!conn.ContainsKey(values[r][c]))
                    {
                        conn[values[r][c]] = new List<int>();
                    }
                    if (!conn[values[r][c]].Any(v => v == point))
                    {
                        conn[values[r][c]].Add(point);
                    }
                }
            }

            var coords = new Dictionary<int, (int x, int y)>();

            var grid = new int[(int)Math.Sqrt(conn.Count), (int)Math.Sqrt(conn.Count)];

            // Start at a corner and assign coordinates
            var topLeft = conn.First(v => v.Value.Count == 2).Key;

            // First row
            coords[topLeft] = (0, 0);
            grid[0, 0] = topLeft;

            // Pick a neighbor, and decide direction
            var neighbor = conn[topLeft].First();

            coords[neighbor] = (1, 0);
            grid[0, 1] = neighbor;

            int totCoords = 0;

            // First two points are done, do first row
            int xpos = 1;
            while (conn[neighbor].Any(x => !coords.ContainsKey(x) && conn[x].Count == 3))
            {
                xpos++;
                var p = conn[neighbor].First(x => !coords.ContainsKey(x) && conn[x].Count == 3);
                coords[p] = (xpos, 0);
                grid[0, xpos] = p;
                neighbor = p;
            }
            {
                var p = conn[neighbor].First(x => !coords.ContainsKey(x) && conn[x].Count == 2);
                coords[p] = (xpos + 1, 0);
                grid[0, xpos + 1] = p;
            }
            Console.WriteLine($"Row 1: {coords.Count}");
            totCoords += coords.Count;

            // Now do the rest of the rows
            int ypos = 0;

            while (conn[topLeft].Any(x => !coords.ContainsKey(x) && (conn[x].Count == 3 || conn[x].Count == 2)))
            {
                ypos++;

                for (int x = 0; x < grid.GetLength(1); x++)
                {
                    if (conn[grid[ypos-1, x]].Count(v => !coords.ContainsKey(v)) != 1)
                    {
                        throw new Exception("Should not happen");
                    }
                    var p = conn[grid[ypos - 1, x]].First(v => !coords.ContainsKey(v));
                    grid[ypos, x] = p;
                    coords[p] = (x, ypos);
                }

                topLeft = grid[ypos, 0];

                Console.WriteLine($"Row {ypos + 1}: {coords.Count - totCoords}");
                totCoords = coords.Count;
            }

            Console.WriteLine($"Total coords: {coords.Count}");


            //var keys = coords.Keys.OrderBy(v => v).ToArray();

            // Tranformation was calculated in Excel, and is (60 - y, 26 + x) for this data set.

            foreach (var key in new[] { 1, 2, 3, 2026 })
            {
                Console.WriteLine($"Position for ID {key} is {coords[key]}");
                Console.WriteLine($"Transformed position for ID {key} is ({60 - coords[key].y}, {26 + coords[key].x})");
            }
            Console.WriteLine($"Number of coords: {coords.Count}");


            long sum = 0;


            Console.WriteLine($"Answer is {sum}");
        }

    }
}
