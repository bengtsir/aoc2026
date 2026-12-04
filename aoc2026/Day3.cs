using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace aoc2026
{
    internal class Day3
    {
        public void Part1()
        {
            var testData = new[]{
new[]{
"#...#",
".....",
".....",
".....",
"#...#",
},
new[]{
".#..#",
".....",
".....",
".#..#",
".....",
},
new[]{
".....",
".....",
".##..",
".##..",
".....",
},
new[]{
"#.###",
".##.#",
"##.##",
".#.#.",
".##.#",
},
new[]{
"#..#",
".##.",
".##.",
"#..#",
},
new[]{
"#...#",
".....",
"..#.#",
".....",
"#.#.#",
},
new[]{
"#...#..",
".......",
"..#...#",
".......",
"#...#..",
".......",
"..#...#",
},
new[]{
".##..",
".##.#",
".....",
"#.##.",
"..##.",
},
new[]{
"#.#.#",
".....",
"#.#.#",
".....",
"#.#.#",
},
new[]{
"#####",
"#####",
"#####",
"#####",
"#####",
}
};
            /*
            foreach (var test in testData)
            {
                var map = test.Select(row => row.ToArray()).ToArray();
                long count = 0;
                for (var row = 0; row < map.Length - 1; row++)
                {
                    for (var col = 0; col < map[row].Length - 1; col++)
                    {
                        if (map[row][col] == '#')
                        {
                            for (int i = col + 1; i < map[row].Length; i++)
                            {
                                if (map[row][i] == '#')
                                {
                                    // Candidate for a square, check if the other two corners are also '#'
                                    if (row + (i - col) < map.Length && map[row + (i - col)][col] == '#' && map[row + (i - col)][i] == '#')
                                    {
                                        count++;
                                    }
                                }
                            }
                        }
                    }
                }
                Console.WriteLine($"Answer is {count}");
            }
            */

            var data = File.ReadAllLines(@"data\day3.txt");



            var map = data.Select(row => row.ToArray()).ToArray();

            long count = 0;

            for (var row = 0; row < map.Length - 1; row++)
            {
                for (var col = 0; col < map[row].Length - 1; col++)
                {
                    if (map[row][col] == '#')
                    {
                        for (int i = col + 1; i < map[row].Length; i++)
                        {
                            if (map[row][i] == '#')
                            {
                                // Candidate for a rectangle, check if the other two corners are also '#'
                                    // Candidate for a square, check if the other two corners are also '#'
                                    if (row + (i - col) < map.Length && map[row + (i - col)][col] == '#' && map[row + (i - col)][i] == '#')
                                    {
                                        count++;
                                    }
                            }
                        }
                    }
                }
            }

            Console.WriteLine($"Answer is {count}");
        }

        public void Part2()
        {
            var testData = new[]{
new[]{
"#...#",
".....",
".....",
".....",
"#...#",
},
new[]{
".#...",
"....#",
".....",
"#....",
"...#.",
},
new[]{
"..#..",
".....",
"#...#",
".....",
"..#..",
},
new[]{
"....#..",
".......",
"#......",
".......",
"......#",
".......",
"..#....",
},
new[]{
"#..#..#",
".......",
".......",
"#..#..#",
".......",
".......",
"#..#..#",
},
new[]{
"..#....",
"....#..",
".#....#",
"...#...",
"#....#.",
"..#....",
"....#..",
},
new[]{
"#.###",
".##.#",
"##.##",
".#.#.",
".##.#",
},
new[]{
"#######",
"#######",
"#######",
"#######",
"#######",
"#######",
"#######",
}
}
;
            var data = File.ReadAllLines(@"data\day3.txt");

            var map = data.Select(row => row.ToArray()).ToArray();

            long count = 0;

            for (var row = 0; row < map.Length; row++)
            {
                for (var col = 0; col < map[row].Length; col++)
                {
                    if (map[row][col] == '#')
                    {
                        // Search only in bottom right quadrant to avoid double counting
                        for (int i = row; i < map.Length; i++)
                        {
                            for (int j = col + 1; j < map[i].Length; j++)
                            {
                                if (map[i][j] == '#')
                                {
                                    var yd = i - row;
                                    var xd = j - col;

                                    // Point 3
                                    var yt = row + yd + xd;
                                    var xt = col + xd - yd;

                                    if (!IsInside(map.Length, map[0].Length, xt, yt) || map[yt][xt] != '#')
                                    {
                                        continue;
                                    }

                                    // Point 4
                                    yt = row + xd;
                                    xt = col - yd;

                                    if (!IsInside(map.Length, map[0].Length, xt, yt) || map[yt][xt] != '#')
                                    {
                                        continue;
                                    }

                                    count++;
                                }
                            }
                        }
                    }
                }
            }

            Console.WriteLine($"Answer is {count}");

        }

        private bool IsInside(int mapHeight, int mapWidth, int col, int row)
        {
            return (row >= 0) && (row < mapHeight) && (col >= 0) && (col < mapWidth);
        }
    }
}
