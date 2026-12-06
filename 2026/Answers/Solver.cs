using System;
using System.Diagnostics;

namespace AdventOfCode;

public partial class Solver
{
	public static int AvailableDays => Answers.Length - 1;

	public static partial Solution Solve(int day, ReadOnlySpan<char> data);

	public static (Value, Value, Value, Value) SolveExample(int day)
	{
		var stopWatch = new Stopwatch();
		stopWatch.Start();
		var solution = Solve(day, DataExamples[day]);
		stopWatch.Stop();

		Console.Write("Example solution: ");
		Console.ForegroundColor = ConsoleColor.DarkBlue;
		Console.Write(solution.Part1);
		Console.ForegroundColor = ConsoleColor.DarkGray;
		Console.Write(" | ");
		Console.ForegroundColor = ConsoleColor.DarkBlue;
		Console.Write(solution.Part2);
		Console.ForegroundColor = ConsoleColor.DarkGray;
		Console.WriteLine($" ({stopWatch.Elapsed})");
		Console.ResetColor();

		var correctSolution = AnswersExample[day];

		if (correctSolution.Part1 != solution.Part1)
		{
			Console.ForegroundColor = ConsoleColor.Yellow;
			Console.Write("Part 1 example answer is wrong, expected: ");
			Console.WriteLine(correctSolution.Part1);
			Console.ResetColor();
		}

		if (correctSolution.Part2 != solution.Part2)
		{
			Console.ForegroundColor = ConsoleColor.Yellow;
			Console.Write("Part 2 example answer is wrong, expected: ");
			Console.WriteLine(correctSolution.Part2);
			Console.ResetColor();
		}

		return (correctSolution.Part1, solution.Part1, correctSolution.Part2, solution.Part2);
	}
}
