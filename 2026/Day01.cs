#:project ../common/common.csproj

using Common;

var lines = Helpers.ReadInputFile();

var r1 = lines
    .GroupBy(int.Parse)
    .OrderByDescending(g => g.Count())
    .Select(g => g.Key)
    .Take(3)
    .Aggregate((a, b) => a * b);

Console.WriteLine(r1);


var r2 = lines
    .GroupBy(int.Parse)
    .OrderBy(g => g.Count())
    .Select(g => g.Key)
    .Take(3)
    .Aggregate((a, b) => a * b);

Console.WriteLine(r2);