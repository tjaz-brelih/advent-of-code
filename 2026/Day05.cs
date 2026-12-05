#:project ../common/common.csproj

using Common;

var line = Helpers.ReadInputFile()[0];

var buttonRanges = line.IndexesOf('[').Select(x =>
{
    var part = line.AsSpan()[(x + 1)..];
    var end = part.IndexOf(']');

    return new Range(x + 1, x + end + 1);
}).ToList();


HashSet<long> numbers = [];
var buttonPresses = new Stack<Range>();

for (var i = 0; i < buttonRanges.Count; i++)
{
    buttonPresses.Push(buttonRanges[i]);
    numbers.Add(ProcessButtonPresses(line, buttonPresses));

    for (var j = 0; j < buttonRanges.Count; j++)
    {
        buttonPresses.Push(buttonRanges[j]);
        numbers.Add(ProcessButtonPresses(line, buttonPresses));

        for (var k = 0; k < buttonRanges.Count; k++)
        {
            buttonPresses.Push(buttonRanges[k]);
            numbers.Add(ProcessButtonPresses(line, buttonPresses));
            buttonPresses.Pop();
        }

        buttonPresses.Pop();
    }

    buttonPresses.Pop();
}

var r1 = numbers.Sum();
Console.WriteLine(r1);



static long ProcessButtonPresses(ReadOnlySpan<char> input, Stack<Range> ranges)
{
    var result = 0L;

    foreach (var range in ranges.Reverse())
    {
        if (range.End.Value - range.Start.Value == 1)
        {
            result = result * 10L + (long) char.GetNumericValue(input[range.Start]);            
            continue;
        }

        result = input[range] switch
        {
            ['*', var x] => result *= (long) char.GetNumericValue(x),
            ['/', var x] => result /= (long) char.GetNumericValue(x),
            ['o', ..] => ConvertToOctal(result),
            ['b', ..] => result /= 10L,
            [var a, '-', '>', var b] => ReplaceDigit(result, (int) char.GetNumericValue(a), (int) char.GetNumericValue(b)),
            _ => throw new InvalidOperationException($"Unexpected span: {new string(input[range])}")
        };
    }

    return result;
}


static long ConvertToOctal(long value)
{
    if (value < 8) { return value; }

    var octal = 0L;

    // Based on data we don't expect more than 3 digits
    for (var i = 0; i < 3; i++)
    {
        var part = value & 0b111;
        value >>= 3;
        octal += part * (long) Math.Pow(10, i);
    }

    return octal;
}

static long ReplaceDigit(long result, int oldDigit, int newDigit)
{
    if (result == 0 && oldDigit == 0) { return newDigit; }

    var newResult = 0L;
    var start = true;

    // Based on data we don't expect more than 3 digits
    for (var i = 2; i >= 0; i--)
    {
        var current = result / (long) Math.Pow(10, i);
        if (start && current == 0) { continue; }
        start = false;

        var digit = current % 10;
        if (digit == oldDigit) { digit = newDigit; }

        newResult += digit * (long) Math.Pow(10, i);
    }

    return newResult;
}