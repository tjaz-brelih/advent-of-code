#:project ../common/common.csproj

using Common;
using Coords = (int X, int Y);

var lines = Helpers.ReadInputFile();

var locations = new Dictionary<string, List<Position>>();

foreach (var line in lines)
{
    var span = line.AsSpan();
    var index = span.IndexOf(' ');
    var location = span[..index].ToString();
    span = span[(index + 4)..];

    if (span[0] == 'a') // is at
    {
        span = span[3..];
        index = span.IndexOf(',');

        locations.GetOrCreate(location).Add(new Position((int.Parse(span[..index]), int.Parse(span[(index + 1)..]))));
    }
    else if (span[0] == 'b') // is between
    {
        span = span[8..];
        index = span.IndexOf(' ');

        locations.GetOrCreate(location).Add(new Position(null, span[..index].ToString(), span[(index + 5)..].ToString()));
    }
    else // relative position
    {
        index = span.IndexOf(' ');
        var from = span[(index + 6)..].ToString();

        span = span[..index];
        index = span.IndexOf(',');

        locations.GetOrCreate(location).Add(new Position((int.Parse(span[..index]), int.Parse(span[(index + 1)..])), from));
    }
}

var (r1x, r1y) = new LocationFinder(locations).Find("SHOVEL");
Console.WriteLine($"{r1x},{r1y}");



file record Position(Coords? Coordinates, string? From = null, string? To = null);

file class LocationFinder(Dictionary<string, List<Position>> locations)
{
    private readonly Dictionary<string, Coords> _cache = [];

    public Coords Find(string name)
    {
        if (this._cache.TryGetValue(name, out var coords)) { return coords; }
        
        foreach (var location in locations[name])
        {
            if (location.Coordinates is not null && location.From is null)
            {
                this._cache[name] = location.Coordinates.Value;
            }
            else if (location.Coordinates is not null && location.From is not null)
            {
                var (x, y) = this.Find(location.From);
                this._cache[name] = (x + location.Coordinates.Value.X, y + location.Coordinates.Value.Y);
            }
            else if (location.To is not null)
            {
                var (fromX, fromY) = this.Find(location.From!);
                var (toX, toY) = this.Find(location.To);
                this._cache[name] = ((fromX + toX) / 2, (fromY + toY) / 2);
            }

            if (this._cache.TryGetValue(name, out var cached)) { return cached; }
        }

        return (int.MinValue, int.MinValue);
    }
}