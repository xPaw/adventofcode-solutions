using System;
using System.Diagnostics;

namespace AdventOfCode;

[Answer(4)]
public class Day4 : IAnswer
{
	public Solution Solve(string input)
	{
		var part1 = 0;
		var stride = 0;
		Span<char> all = new char[input.Length];

		foreach (var line in input.EnumerateLines())
		{
			part1 += Check(line);
			line.CopyTo(all[stride..]);
			stride += line.Length;
		}

		var part2 = Check(all[..stride]);

		return new(part1.ToString(), part2.ToString());
	}

	private static int Check(ReadOnlySpan<char> line)
	{
	outer:
		for (var j = 1; j <= line.Length; j++)
		{
			for (var k = 0; k < j; k++)
			{
				var color = '?';

				for (var i = k; i < line.Length; i += j)
				{
					var c = line[i];

					if (c == '?')
					{
						continue;
					}

					if (color == '?')
					{
						color = c;
					}
					else if (color != c)
					{
						continue outer;
					}
				}
			}

			return j;
		}

		throw new UnreachableException();
	}
}
