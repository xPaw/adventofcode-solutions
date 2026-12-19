using System;
using System.Diagnostics;

namespace AdventOfCode;

[Answer(9)]
public class Day9 : IAnswer
{
	public Solution Solve(ReadOnlySpan<char> input)
	{
		var grid = input.ToArray();
		var map = new ReadOnlyGrid(grid, '#');

		Repair(grid, map, preventLoops: false);
		var part1 = Score(map);

		Repair(grid, map, preventLoops: true);
		var part2 = Score(map);

		return new(part1, part2);
	}

	private static void Repair(char[] grid, ReadOnlyGrid map, bool preventLoops)
	{
		bool changed;

		do
		{
			changed = false;

			for (var y = 0; y < map.Height; y++)
			{
				for (var x = 0; x < map.Width; x++)
				{
					var tile = map[y, x];

					if (tile != '.')
					{
						continue;
					}

					var position = new Coord(x, y);
					var t = map[y - 1, x];
					var b = map[y + 1, x];
					var l = map[y, x - 1];
					var r = map[y, x + 1];

					var topLive = Connects(t, Coord.Down);
					var bottomLive = Connects(b, Coord.Up);
					var leftLive = Connects(l, Coord.Right);
					var rightLive = Connects(r, Coord.Left);

					var topDead = t != '.' && !topLive;
					var bottomDead = b != '.' && !bottomLive;
					var leftDead = l != '.' && !leftLive;
					var rightDead = r != '.' && !rightLive;

					if (preventLoops)
					{
						ReadOnlySpan<char> neighbours = [t, b, l, r];

						if (neighbours.Count('.') >= 2)
						{
							var end = position;

							if (topLive)
							{
								end = FindChainEnd(map, position, Coord.Up);
							}
							else if (bottomLive)
							{
								end = FindChainEnd(map, position, Coord.Down);
							}
							else if (leftLive)
							{
								end = FindChainEnd(map, position, Coord.Left);
							}
							else if (rightLive)
							{
								end = FindChainEnd(map, position, Coord.Right);
							}

							topDead |= end == position + Coord.Up;
							bottomDead |= end == position + Coord.Down;
							leftDead |= end == position + Coord.Left;
							rightDead |= end == position + Coord.Right;
						}
					}

					var shape = '.';

					if ((topLive && bottomLive) || (leftDead && rightDead))
					{
						shape = '|';
					}
					else if ((leftLive && rightLive) || (topDead && bottomDead))
					{
						shape = '-';
					}
					else if ((topLive && rightLive) || (bottomDead && leftDead))
					{
						shape = 'L';
					}
					else if ((topLive && leftLive) || (bottomDead && rightDead))
					{
						shape = 'J';
					}
					else if ((bottomLive && rightLive) || (topDead && leftDead))
					{
						shape = 'F';
					}
					else if ((bottomLive && leftLive) || (topDead && rightDead))
					{
						shape = '7';
					}

					if (shape != '.')
					{
						grid[map.PositionOf(position)] = shape;
						changed = true;
					}
				}
			}
		}
		while (changed);
	}

	private static Coord FindChainEnd(ReadOnlyGrid map, Coord start, Coord direction)
	{
		var previous = start;
		var current = start + direction;

		while (map[current] != '.')
		{
			var (first, second) = Connections(map[current]);
			var next = current + first;

			if (next == previous)
			{
				next = current + second;
			}

			previous = current;
			current = next;
		}

		return current;
	}

	private static bool Connects(char tile, Coord direction)
	{
		if (tile == '.' || tile == '#')
		{
			return false;
		}

		var (first, second) = Connections(tile);

		return first == direction || second == direction;
	}

	private static (Coord First, Coord Second) Connections(char tile) => tile switch
	{
		'|' => (Coord.Up, Coord.Down),
		'-' => (Coord.Left, Coord.Right),
		'F' => (Coord.Down, Coord.Right),
		'7' => (Coord.Down, Coord.Left),
		'L' => (Coord.Up, Coord.Right),
		'J' => (Coord.Up, Coord.Left),
		_ => throw new UnreachableException(),
	};

	private static long Score(ReadOnlyGrid map)
	{
		var total = 0L;

		for (var y = 0; y < map.Height; y++)
		{
			for (var x = 0; x < map.Width; x++)
			{
				var tile = map[y, x];
				var score = tile switch
				{
					'|' => 2,
					'-' => 3,
					'F' => 5,
					'7' => 7,
					'L' => 11,
					'J' => 13,
					_ => 0
				};
				score *= y + 1 + x * 1000;
				total += score;
			}
		}

		return total;
	}
}
