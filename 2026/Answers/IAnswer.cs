using System;

namespace AdventOfCode;

public interface IAnswer
{
	public Solution Solve(ReadOnlySpan<char> input);
}
