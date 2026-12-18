using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace AdventOfCode;

[Answer(7)]
public class Day7 : IAnswer
{
	sealed class Equation
	{
		public readonly Dictionary<string, double> Terms = [];
		public double X;
		public double Y;

		public void AddScaled(Equation other, double scale)
		{
			foreach (var (name, coefficient) in other.Terms)
			{
				var sum = Terms.GetValueOrDefault(name) + coefficient * scale;

				if (sum == 0)
				{
					Terms.Remove(name);
				}
				else
				{
					Terms[name] = sum;
				}
			}

			X += other.X * scale;
			Y += other.Y * scale;
		}
	}

	public Solution Solve(ReadOnlySpan<char> input)
	{
		var equations = new List<Equation>();

		foreach (var line in input.EnumerateLines())
		{
			var t = line.ToString().Split(' ');
			var equation = new Equation();

			if (t[2] == "at")
			{
				var coords = t[3].Split(',');
				equation.Terms[t[0]] = 1;
				equation.X = int.Parse(coords[0]);
				equation.Y = int.Parse(coords[1]);
			}
			else if (t[2] == "between")
			{
				equation.Terms[t[0]] = 2;
				equation.Terms[t[3]] = -1;
				equation.Terms[t[5]] = -1;
			}
			else if (t[3] == "from")
			{
				var coords = t[2].Split(',');
				equation.Terms[t[0]] = 1;
				equation.Terms[t[4]] = -1;
				equation.X = int.Parse(coords[0]);
				equation.Y = int.Parse(coords[1]);
			}
			else
			{
				throw new UnreachableException();
			}

			equations.Add(equation);
		}

		foreach (var pivot in equations)
		{
			if (pivot.Terms.Count == 0)
			{
				continue;
			}

			var pivotName = string.Empty;
			var pivotValue = 0.0;

			foreach (var (name, coefficient) in pivot.Terms)
			{
				if (Math.Abs(coefficient) > Math.Abs(pivotValue))
				{
					pivotName = name;
					pivotValue = coefficient;
				}
			}

			foreach (var other in equations)
			{
				if (other != pivot && other.Terms.TryGetValue(pivotName, out var coefficient))
				{
					other.AddScaled(pivot, -coefficient / pivotValue);
				}
			}
		}

		var part1 = Locate(equations, "SHOVEL");
		var part2 = Locate(equations, "X");

		return new(part1, part2);
	}

	private static string Locate(List<Equation> equations, string name)
	{
		foreach (var equation in equations)
		{
			if (equation.Terms.Count == 1 && equation.Terms.TryGetValue(name, out var coefficient))
			{
				var x = (long)Math.Round(equation.X / coefficient);
				var y = (long)Math.Round(equation.Y / coefficient);
				return $"{x},{y}";
			}
		}

		throw new UnreachableException();
	}
}
