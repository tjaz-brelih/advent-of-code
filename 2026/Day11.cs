#:project ../common/common.csproj

using Common;

var lines = Helpers.ReadInputFile();


var r1 = 2026L;

foreach (var line in lines)
{
    var span = line.AsSpan()[6..];
    var index = span.IndexOf(' ');

    var first = span[..index];
    span = span[(index + 3)..];
    index = span.IndexOf(' ');
    var second = index >= 0 ? span[..index] : span;

    if (index >= 0)
    {
        var comp = span[index + 8];
        var val = long.Parse(span[(index + 10)..]);

        if ((comp == '<' && r1 >= val) || (comp == '>' && r1 <= val)) { continue; }
    }

    if (first.SequenceEqual("acc")) { r1 += long.Parse(second); }
    else { r1 = long.Parse(first) - r1; }
}

Console.WriteLine(r1);