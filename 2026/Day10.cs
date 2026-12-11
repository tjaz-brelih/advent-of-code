#:project ../common/common.csproj

using Common;
using Coords = (int X, int Y);

var lines = Helpers.ReadInputFile();

var (regions, _, _) = lines.Aggregate((new List<Dictionary<Coords, char>>(), 0, 0), (acc, line) =>
{
    var (lists, regionIndex, index) = acc;
    if (string.IsNullOrWhiteSpace(line)) { return (lists, regionIndex + 1, 0); }
    if (lists.Count <= regionIndex) { lists.Add([]); }

    var region = lists[regionIndex];
    for (var x = 0; x < line.Length; x++)
    {
        if (line[x] == '.') { continue; }
        region.Add((x, index), line[x]);
    }

    return (lists, regionIndex, index + 1);
});



Coords[] moves = [(-1, 0), (1, 0), (0, -1), (0, 1)];

var r1 = 1L;

foreach (var region in regions)
{
    var regionSteps = 0;

    foreach (var (robotX, robotY) in region.Where(kv => kv.Value == '@').Select(kv => kv.Key))
    {
        var (prev, queue, steps) = (new HashSet<Coords>(), new Queue<(Coords, int)>(), -1);
        queue.Enqueue(((robotX, robotY), 0));

        outer: while (queue.Count > 0)
        {
            (var coords, steps) = queue.Dequeue();

            foreach (var (dx, dy) in moves)
            {
                var newCoords = (coords.X + dx, coords.Y + dy);

                if (region.TryGetValue(newCoords, out var val))
                {
                    if (val == '#') { continue; }
                    if (val == 'S') { steps += 1; break outer; }
                }

                if (prev.Contains(newCoords)) { continue; }

                queue.Enqueue((newCoords, steps + 1));
                prev.Add(newCoords);
            }
        }
        regionSteps += steps;
    }
    r1 *= regionSteps;
}

Console.WriteLine(r1);
