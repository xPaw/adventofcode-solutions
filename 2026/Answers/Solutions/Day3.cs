using System;

namespace AdventOfCode;

[Answer(3)]
public class Day3 : IAnswer
{
	public Solution Solve(string input)
	{
		var part1 = 0;
		var part2 = 0;
		var grid = new ReadOnlyGrid(input);

		for (var y = 0; y < grid.Height; y++)
		{
			for (var x = 0; x < grid.Width; x++)
			{
				if (grid[y, x] != '#')
				{
					continue;
				}

				var maxDx = Math.Min(grid.Width - 1 - x, grid.Height - 1 - y);

				for (var dx = 1; dx <= maxDx; dx++)
				{
					var maxDy = Math.Min(x, grid.Height - 1 - y - dx);

					for (var dy = 0; dy <= maxDy; dy++)
					{
						if (grid[y + dy, x + dx] == '#' && grid[y + dx, x - dy] == '#' && grid[y + dy + dx, x + dx - dy] == '#')
						{
							part2++;

							if (dy == 0)
							{
								part1++;
							}
						}
					}
				}
			}
		}

		return new(part1.ToString(), part2.ToString());
	}
}
