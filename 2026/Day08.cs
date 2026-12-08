#:project ../common/common.csproj

using Common;

var lines = Helpers.ReadInputFile();

var seed = lines[0][6..];
var start = long.Parse(lines[1].AsSpan()[16..]);
var length = int.Parse(lines[2].AsSpan()[17..]);


PrintSolution(seed, start, length);
PrintSolution(seed, start + 100000000000000, length);


static void PrintSolution(ReadOnlySpan<char> seed, long start, int length)
{
    for (var index = start - 1; index < start - 1 + length; index++) { Console.Write(GetOriginalChar(seed, index)); }
    Console.WriteLine();   
}

static char GetOriginalChar(ReadOnlySpan<char> input, long index)
{
    do
    {
        var offset = index - input.Length + 1;
        var step = (long)Math.Ceiling((Math.Sqrt(8 * offset + 1) - 1) / 2.0);

        var stepEndIndex = (step * (step + 1) / 2) + input.Length - 1;
        var stepStartIndex = stepEndIndex - step + 1;

        var mirrorStartIndex = step - 1;
        var mirrorEndIndex = mirrorStartIndex + step - 1;

        index = mirrorEndIndex - index + stepStartIndex;
    } while (index >= input.Length);

    return input[(int)index];
}
