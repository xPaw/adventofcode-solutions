using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace AdventOfCode;

[Answer(5)]
public class Day5 : IAnswer
{
	public Solution Solve(string input)
	{
		var span = input.AsSpan();
		var buttons = new List<Func<int, int>>(16);

		foreach (var range in span.Split(' '))
		{
			var token = span[range][1..^1];

			if (token.Length > 1 && token[1] == '-')
			{
				var from = token[0];
				var to = token[3];
				buttons.Add(v => Replace(v, from, to));
			}
			else if (char.IsAsciiDigit(token[0]))
			{
				var digit = token[0] - '0';
				buttons.Add(v => Append(v, digit));
			}
			else if (token[0] == 'b')
			{
				buttons.Add(Backspace);
			}
			else if (token[0] == 'o')
			{
				buttons.Add(Octal);
			}
			else if (token[0] == '*')
			{
				var factor = token[1] - '0';
				buttons.Add(v => Multiply(v, factor));
			}
			else if (token[0] == '/')
			{
				var divisor = token[1] - '0';
				buttons.Add(v => Divide(v, divisor));
			}
			else
			{
				throw new UnreachableException();
			}
		}

		var seen = new HashSet<int>(128);

		foreach (var a in buttons)
		{
			var av = a(0);
			seen.Add(av);

			foreach (var b in buttons)
			{
				var bv = b(av);
				seen.Add(bv);

				foreach (var c in buttons)
				{
					seen.Add(c(bv));
				}
			}
		}

		var part1 = seen.Sum();
		var part2 = 0;
		var queue = new Queue<int>();
		var visited = new bool[10000];
		queue.Enqueue(0);
		visited[0] = true;

		while (queue.Count > 0)
		{
			var current = queue.Dequeue();

			foreach (var button in buttons)
			{
				var next = button(current);

				if (next < visited.Length && !visited[next])
				{
					part2 += next;
					visited[next] = true;
					queue.Enqueue(next);
				}
			}
		}

		return new(part1.ToString(), part2.ToString());
	}

	private static int Multiply(int value, int factor) => value * factor;

	private static int Divide(int value, int divisor) => value / divisor;

	private static int Append(int value, int digit) => value * 10 + digit;

	private static int Backspace(int value) => value / 10;

	private static int Octal(int value)
	{
		var result = 0;
		var place = 1;

		while (value > 0)
		{
			result += value % 8 * place;
			value /= 8;
			place *= 10;
		}

		return result;
	}

	private static int Replace(int value, char from, char to)
	{
		Span<char> buffer = stackalloc char[11];
		value.TryFormat(buffer, out var length);
		var digits = buffer[..length];
		digits.Replace(from, to);
		return int.Parse(digits);
	}
}
