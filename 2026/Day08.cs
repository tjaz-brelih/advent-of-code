#:project ../common/common.csproj

using Common;

var lines = Helpers.ReadInputFile();

var seed = lines[0][6..];
var start = int.Parse(lines[1].AsSpan()[16..]);
var length = int.Parse(lines[2].AsSpan()[17..]);


var password = new List<char>(seed);
var index = 0;

while (password.Count < start + length)
{
    for (var i = index + index; i >= index; i--)
    {
        password.Add(password[i]);
    }

    index++;
}

PrintResult(password, start, length);




static void PrintResult(IEnumerable<char> result, int start, int length)
{
    foreach (var c in result.Skip(start - 1).Take(length)) { Console.Write(c); }
}