using System;
using System.Collections.Generic;

namespace AdventOfCode;

[Answer(11)]
public class Day11 : IAnswer
{
	public Solution Solve(ReadOnlySpan<char> input)
	{
		var part1 = 2026L;
		var part2 = 0L;
		var infinity = long.MaxValue / 4;
		var boundaries = new List<(long Position, long Change)>
		{
			(-infinity, 1),
			(infinity, -1),
		};

		foreach (var line in input.EnumerateLines())
		{
			var tokens = line.ToString().Split(' ');
			var mirror = tokens[3] == "-";
			var x = long.Parse(mirror ? tokens[2] : tokens[4]);
			var conditional = tokens.Length > 5;
			var greater = conditional && tokens[7] == ">";
			var y = conditional ? long.Parse(tokens[8]) : 0;
			var cut = greater ? y + 1 : y;

			bool Runs(long value)
			{
				if (!conditional)
				{
					return true;
				}

				return greater ? value > y : value < y;
			}

			(long Position, long Change) Move(long position, long change)
			{
				if (mirror)
				{
					return (x - position + 1, -change);
				}

				return (position + x, change);
			}

			if (Runs(part1))
			{
				part1 = mirror ? x - part1 : part1 + x;
			}

			var below = 0L;

			for (var i = 0; i < boundaries.Count; i++)
			{
				var (position, change) = boundaries[i];

				if (position < cut)
				{
					below += change;
				}

				if (Runs(position))
				{
					boundaries[i] = Move(position, change);
				}
			}

			if (conditional)
			{
				var moved = greater ? below : -below;

				boundaries.Add(Move(cut, moved));
				boundaries.Add((cut, -moved));
			}
		}

		foreach (var (position, change) in boundaries)
		{
			if (position <= 2026)
			{
				part2 += change;
			}
		}

		return new(part1, part2);
	}
}
