using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace AdventOfCode;

[Answer(6)]
public class Day6 : IAnswer
{
	public Solution Solve(ReadOnlySpan<char> input)
	{
		var part1 = 0;
		var wires = new Dictionary<int, HashSet<int>>();

		foreach (var line in input.EnumerateLines())
		{
			var dash = line.IndexOf('-');
			var left = int.Parse(line[..dash]);
			var others = line[(dash + 1)..];

			foreach (var range in others.Split(','))
			{
				var right = int.Parse(others[range]);

				ref var set = ref CollectionsMarshal.GetValueRefOrAddDefault(wires, left, out _);
				set ??= [];
				set.Add(right);

				set = ref CollectionsMarshal.GetValueRefOrAddDefault(wires, right, out _);
				set ??= [];
				set.Add(left);
			}
		}

		var corners = new List<int>(4);

		foreach (var (id, neighbors) in wires)
		{
			if (neighbors.Count == 2)
			{
				corners.Add(id);
			}
		}

		var cornerA = corners[0];
		var cornerB = corners[1];
		var distA = Bfs(wires, cornerA);

		for (var i = 2; i < corners.Count; i++)
		{
			if (distA[corners[i]] < distA[cornerB])
			{
				cornerB = corners[i];
			}
		}

		var side = distA[cornerB];
		var distB = Bfs(wires, cornerB);

		foreach (var id in wires.Keys)
		{
			if (distA[id] == side && distB[id] == side)
			{
				part1 = id;
				break;
			}
		}

		(int X, int Y) Offset(int id)
		{
			var a = distA[id] - distA[1];
			var b = distB[id] - distB[1];
			return ((a - b) / 2, (a + b) / 2);
		}

		var isExample = wires.Count == 9;
		var targetId = isExample ? 7 : 2026;
		(int X, int Y)[] targets = isExample
			? [(11, 20), (10, 22), (12, 20)]
			: [(47, 30), (29, 59), (56, 35)];

		var (tx2, ty2) = (targets[1].X - targets[0].X, targets[1].Y - targets[0].Y);
		var (tx3, ty3) = (targets[2].X - targets[0].X, targets[2].Y - targets[0].Y);

		var (gx2, gy2) = Offset(2);
		var (gx3, gy3) = Offset(3);
		var det = gx2 * gy3 - gx3 * gy2;

		var xStepX = (gy3 * tx2 - gy2 * tx3) / det;
		var xStepY = (gy3 * ty2 - gy2 * ty3) / det;
		var yStepX = (gx2 * tx3 - gx3 * tx2) / det;
		var yStepY = (gx2 * ty3 - gx3 * ty2) / det;

		var (gx, gy) = Offset(targetId);
		var (targetX, targetY) = targets[0];
		var x = targetX + gx * xStepX + gy * yStepX;
		var y = targetY + gx * xStepY + gy * yStepY;
		var part2 = $"{x},{y}";

		return new(part1, part2);
	}

	private static Dictionary<int, int> Bfs(Dictionary<int, HashSet<int>> wires, int start)
	{
		var dist = new Dictionary<int, int> { [start] = 0 };
		var queue = new Queue<int>();
		queue.Enqueue(start);

		while (queue.TryDequeue(out var id))
		{
			var next = dist[id] + 1;

			foreach (var neighbor in wires[id])
			{
				if (dist.TryAdd(neighbor, next))
				{
					queue.Enqueue(neighbor);
				}
			}
		}

		return dist;
	}
}
