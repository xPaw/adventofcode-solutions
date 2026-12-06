namespace AdventOfCode;

public readonly record struct Value
{
	private readonly long Number;
	private readonly string? Text;

	private Value(long number, string? text)
	{
		Number = number;
		Text = text;
	}

	public static implicit operator Value(long value) => new(value, null);
	public static implicit operator Value(string value) => new(0, value);

	public override string ToString() => Text ?? Number.ToString();
}

public readonly record struct Solution(Value Part1, Value Part2);
