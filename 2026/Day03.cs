#:project ../common/common.csproj

using Common;
using XY = (int X, int Y);

var lines = Helpers.ReadInputFile();
var coords = new HashSet<XY>();

for (int i = 0; i < lines.Count; i++)
{
    var line = lines[i];
    for (int j = 0; j < line.Length; j++)
    {
        if (line[j] == '#') { coords.Add((j, i)); }
    }
}


var r1 = 0;

foreach (var (x, y) in coords)
{
    var right = coords.Where(xy => xy.Y == y && xy.X > x);

    foreach (var (rX, _) in right)
    {
        var dY = rX - x + y;
        if (coords.Contains((x, dY)) && coords.Contains((rX, dY))) { r1++; }
    }
}

Console.WriteLine(r1);


var r2 = 0;

foreach (var (x, y) in coords)
{
    var next = coords.Where(xy => xy.X > x && xy.Y >= y);
    foreach (var (nX, nY) in next)
    {
        var dX = nX - x;
        var dY = nY - y;

        if (coords.Contains((x - dY, y + dX)) && coords.Contains((nX - dY, nY + dX))) { r2++; }
    }
}

Console.WriteLine(r2);