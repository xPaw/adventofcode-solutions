using System;
using System.Collections.Generic;

namespace AdventOfCode;

[Answer(12)]
public class Day12 : IAnswer
{
	private const int Down = 0;
	private const int Right = 1;
	private const int Left = 2;
	private const int Up = 3;

	public Solution Solve(ReadOnlySpan<char> input)
	{
		var recursive = new Dictionary<char, string>();
		var mundane = new Dictionary<char, string>();
		var blocks = input.ToString().Split("\n\n");

		for (var i = 0; i < blocks.Length; i += 3)
		{
			var name = blocks[i][^3];
			recursive[name] = blocks[i + 1];
			mundane[name] = blocks[i + 2];
		}

		var wall = new long[4, 4];
		var floor = new long[,]
		{
			{ 0, 1, 1, 1 },
			{ 1, 0, 1, 1 },
			{ 1, 1, 0, 1 },
			{ 1, 1, 1, 0 },
		};

		var tiles = new Dictionary<char, long[,]>
		{
			['#'] = wall,
			['.'] = floor,
		};

		var rooms = MeasureAll(mundane, tiles);

		for (var expansion = 0; expansion <= 8; expansion++)
		{
			rooms = MeasureAll(recursive, rooms);
		}

		var part1 = rooms['T'][Left, Right] - 1;

		return new(part1, 0);
	}

	private static Dictionary<char, long[,]> MeasureAll(Dictionary<char, string> grids, Dictionary<char, long[,]> tiles)
	{
		var measured = new Dictionary<char, long[,]>();

		foreach (var (name, grid) in grids)
		{
			measured[name] = Measure(new ReadOnlyGrid(grid), tiles);
		}

		return measured;
	}

	private static long[,] Measure(ReadOnlyGrid grid, Dictionary<char, long[,]> tiles)
	{
		var last = grid.Width - 1;
		var middle = last / 2;
		var steps = new long[4, 4];

		Walk(grid, Left, new Coord(0, middle), Left, 0);
		Walk(grid, Up, new Coord(middle, 0), Up, 0);
		Walk(grid, Right, new Coord(last, middle), Right, 0);
		Walk(grid, Down, new Coord(middle, last), Down, 0);

		return steps;

		void Walk(ReadOnlyGrid grid, int door, Coord position, int entered, long walked)
		{
			var tile = tiles[grid[position]];

			for (var exit = 0; exit < 4; exit++)
			{
				var cost = tile[entered, exit];

				if (cost == 0)
				{
					continue;
				}

				var next = position + Coord.Directions[exit];
				var outside = grid[next] == '\0';

				if (outside)
				{
					steps[door, exit] = walked + cost;
					continue;
				}

				var opposite = 3 - exit;

				Walk(grid, door, next, opposite, walked + cost);
			}
		}
	}
}
