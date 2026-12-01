using System;
using System.Collections.Generic;
using System.Linq;

namespace AdventOfCode;

[Answer(1)]
public class Day1 : IAnswer
{
	public Solution Solve(string input)
	{
		var counts = new Dictionary<int, int>();

		foreach (var line in input.EnumerateLines())
		{
			if (!int.TryParse(line, out var value))
			{
				throw new InvalidOperationException();
			}

			counts.TryGetValue(value, out var currentCount);
			counts[value] = currentCount + 1;
		}

		var sorted = counts.OrderBy(static kv => kv.Value).Select(static kv => kv.Key).ToArray();

		var part1 = sorted[^1] * sorted[^2] * sorted[^3];
		var part2 = sorted[0] * sorted[1] * sorted[2];

		return new(part1.ToString(), part2.ToString());
	}
}
