using System;

namespace AdventOfCode;

[Answer(2)]
public class Day2 : IAnswer
{
	const string Waypoints = "roygbv";

	public Solution Solve(string input)
	{
		var prev = 0;
		var part1 = 0;
		var back = 0;

		foreach (var c in input)
		{
			var pos = Waypoints.IndexOf(c);

			part1 += (pos - prev + Waypoints.Length - 1) % Waypoints.Length + 1;
			back = Math.Max(back, (Waypoints.Length - pos) % Waypoints.Length);
			prev = pos;
		}

		var part2 = Waypoints.Length * input.Length - back;

		return new(part1.ToString(), part2.ToString());
	}
}
