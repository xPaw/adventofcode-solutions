using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace AdventOfCode;

[Answer(10)]
public class Day10 : IAnswer
{
	public Solution Solve(ReadOnlySpan<char> input)
	{
		var part1 = 1L;
		var part2 = 1L;

		foreach (var range in input.Split("\n\n"))
		{
			var region = input[range];
			var stride = region.IndexOf('\n') + 1;
			ReadOnlySpan<int> offsets = [1, -1, stride, -stride];

			var distances = DistancesToShelter(region, offsets);
			var robots = new StringBuilder();
			var instructions = 0;

			for (var i = 0; i < region.Length; i++)
			{
				if (region[i] == '@')
				{
					robots.Append((char)i);
					instructions += distances[i];
				}
			}

			part1 *= instructions;
			part2 *= Broadcast(region, offsets, distances, robots.ToString());
		}

		return new(part1, part2);
	}

	static int[] DistancesToShelter(ReadOnlySpan<char> grid, ReadOnlySpan<int> offsets)
	{
		var distances = new int[grid.Length];
		var activeTiles = new Queue<int>(256);

		Array.Fill(distances, -1);

		for (var i = 0; i < grid.Length; i++)
		{
			if (grid[i] == 'S')
			{
				distances[i] = 0;
				activeTiles.Enqueue(i);
			}
		}

		while (activeTiles.TryDequeue(out var tile))
		{
			foreach (var offset in offsets)
			{
				var next = tile + offset;

				if (grid[next] != '#' && distances[next] < 0)
				{
					distances[next] = distances[tile] + 1;
					activeTiles.Enqueue(next);
				}
			}
		}

		return distances;
	}

	static int Broadcast(ReadOnlySpan<char> region, ReadOnlySpan<int> offsets, int[] distances, string start)
	{
		var activeStates = new PriorityQueue<string, int>(1024);
		var visitedStates = new HashSet<string>(1024);
		Span<char> moved = stackalloc char[start.Length];

		activeStates.Enqueue(start, Farthest(distances, start));

		while (activeStates.TryDequeue(out var robots, out var estimate))
		{
			var farthest = Farthest(distances, robots);

			if (farthest == 0)
			{
				return estimate;
			}

			if (!visitedStates.Add(robots))
			{
				continue;
			}

			var cost = estimate - farthest + 1;

			foreach (var offset in offsets)
			{
				for (var i = 0; i < moved.Length; i++)
				{
					var position = robots[i] + offset;

					moved[i] = region[position] == '#' ? robots[i] : (char)position;
				}

				var next = new string(moved);

				activeStates.Enqueue(next, cost + Farthest(distances, next));
			}
		}

		throw new UnreachableException();
	}

	static int Farthest(int[] distances, string robots)
	{
		var farthest = 0;

		foreach (var robot in robots)
		{
			farthest = Math.Max(farthest, distances[robot]);
		}

		return farthest;
	}
}
