using System;

namespace AdventOfCode;

[Answer(8)]
public class Day8 : IAnswer
{
	public Solution Solve(ReadOnlySpan<char> input)
	{
		var i = 0;
		var seed = ReadOnlySpan<char>.Empty;
		var passwordStart = 0;
		var passwordLength = 0;

		foreach (var line in input.EnumerateLines())
		{
			if (i == 0)
			{
				seed = line["Seed: ".Length..];
			}
			else if (i == 1)
			{
				passwordStart = int.Parse(line["Password start: ".Length..]);
			}
			else if (i == 2)
			{
				passwordLength = int.Parse(line["Password length: ".Length..]);
			}

			i++;
		}

		var part1 = Solve(seed, passwordStart, passwordLength);
		var part2 = Solve(seed, passwordStart + 100_000_000_000_000L, passwordLength);

		return new(part1, part2);
	}

	private static string Solve(ReadOnlySpan<char> seed, long start, int length)
	{
		var password = new char[length];

		for (var i = 0; i < length; i++)
		{
			var index = start - 1 + i;

			while (index >= seed.Length)
			{
				var offset = index - seed.Length;
				var chunk = ((long)Math.Sqrt(8 * offset + 1) - 1) / 2;
				var chunkOffset = offset - chunk * (chunk + 1) / 2;
				index = 2 * chunk - chunkOffset;
			}

			password[i] = seed[(int)index];
		}

		return new string(password);
	}
}
