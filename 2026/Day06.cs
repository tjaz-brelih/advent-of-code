#:project ../common/common.csproj

using Common;

var lines = Helpers.ReadInputFile();


var lights = CreateLights(lines);

while (lights.Keys.Count > 1)
{
    // We need to copy the key list since we will be modifying the dictionary inside the loop
    foreach (var light in lights.Where(x => x.Value.Count < 4).Select(x => x.Key).ToList())
    {
        lights.Remove(light);
        foreach (var neighbor in lights.Values) { neighbor.Remove(light); }
    }
}

var r1 = lights.Single().Key;
Console.WriteLine(r1);



lights = CreateLights(lines);

Dictionary<int, (int, int)> grid = new() { { 1, (47, 30) }, { 2, (29, 59) }, { 3, (56, 35) } };
var target = 2026;

var distances = CalculateDistances(lights, grid, target);
var r2 = CalculateCoordinates(grid, distances);
// Solution is not complete, since the method can return multiple solutions.
Console.WriteLine(string.Join(", ", r2));



static Dictionary<int, HashSet<int>> CreateLights(IEnumerable<string> lines)
{
    var lights = new Dictionary<int, HashSet<int>>();

    foreach (var line in lines)
    {
        var span = line.AsSpan();

        var dash = span.IndexOf('-');
        var source = int.Parse(span[..dash]);
        var targets = span[(dash + 1)..];

        var set = lights.GetOrCreate(source);

        while (true)
        {
            var comma = targets.IndexOf(',');
            var toParse = comma == -1 ? targets : targets[..comma];

            var value = int.Parse(toParse);
            set.Add(value);
            lights.GetOrCreate(value).Add(source);

            if (comma == -1) { break; }

            targets = targets[(comma + 1)..];
        }
    }

    return lights;
}


static Dictionary<int, int> CalculateDistances(Dictionary<int, HashSet<int>> lights, Dictionary<int, (int, int)> grid, int target)
{
    var distances = new Dictionary<int, int>();
    var visited = new HashSet<int>();
    var q = new Queue<(int Light, int Distance)>();

    q.Enqueue((target, 0));

    while (distances.Count < grid.Count)
    {
        var (light, distance) = q.Dequeue();
        if (grid.ContainsKey(light)) { distances[light] = distance; }

        foreach (var neighbor in lights[light])
        {
            if (visited.Contains(neighbor)) { continue; }

            visited.Add(neighbor);
            q.Enqueue((neighbor, distance + 1));
        }
    }

    return distances;
}

static List<(int X, int Y)> CalculateCoordinates(Dictionary<int, (int X, int Y)> grid, Dictionary<int, int> distances)
{
    var (key, coords) = grid.First();
    var others = grid.Where(kv => kv.Key != key).ToList();

    var distance = distances[key];

    var range = Enumerable.Range(0, distance - 1);

    return range.Select(x => (distance - x, x))
        .Concat(range.Select(x => (-x, distance - x)))
        .Concat(range.Select(x => (-distance + x, -x)))
        .Concat(range.Select(x => (x, -distance + x)))
        .Select(kv => (coords.X + kv.Item1, coords.Y + kv.Item2))
        .Where(coord => others.All(l => distances[l.Key] == Distance(l.Value, coord)))
        .ToList();
}

static int Distance((int X, int Y) a, (int X, int Y) b) => Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);