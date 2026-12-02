#:project ../common/common.csproj

using Common;


var lines = Helpers.ReadInputFile();
var order = "roygbv";


var r1 = lines[0].Aggregate((Walked: 0, Index: 0), (acc, next) =>
{
    var (walked, index) = Walk(order, acc.Index, next);
    return (acc.Walked + walked, index);
}).Walked;

Console.WriteLine(r1);



var instructions = lines[0].GroupBy(x => x).ToDictionary(x => x.Key, x => x.Count());
var index = 0;
var r2 = 0;

while (instructions.Keys.Count > 0)
{
    var next = instructions.Keys.Select(x => new { Key = x, Distance = Walk(order, index, x) }).MaxBy(x => x.Distance)!;

    (var walked, index) = next.Distance;
    r2 += walked;

    if (--instructions[next.Key] == 0) { instructions.Remove(next.Key); }
}

Console.WriteLine(r2);



static (int Walked, int Index) Walk(ReadOnlySpan<char> line, int index, char next)
{
    var indexOf = line.IndexOf(next);
    return (indexOf > index ? indexOf - index : line.Length - (index - indexOf), indexOf);
}