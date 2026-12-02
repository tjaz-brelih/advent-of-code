using System.Text;
using System.CommandLine;


Option<string> yearOption = new("--year", "-y") { Required = true };
Option<string> dayOption = new("--day", "-d") { Required = true };

RootCommand root = new();
root.Options.Add(yearOption);
root.Options.Add(dayOption);

root.SetAction(p =>
{
    var year = p.GetRequiredValue(yearOption);
    var day = NormalizeDay(p.GetRequiredValue(dayOption));

    GenerateDay(year, day);
});

return root.Parse(args).Invoke();



static string NormalizeDay(string day) => day.Length == 1 ? $"0{day}" : day;

static void GenerateDay(string year, string day)
{
    Directory.CreateDirectory(year);

    WriteNew(Path.Combine(year, $"Day{day}.cs"), GenerateProgramContent());
    WriteNew(Path.Combine(year, $"Day{day}.input.txt"), string.Empty);
}

static void WriteNew(string path, string content)
{
    if (File.Exists(path))
    {
        Console.WriteLine($"Skipped existing {path}");
        return;
    }

    File.WriteAllText(path, content, Encoding.UTF8);
    Console.WriteLine($"Created {path}");
}

static string GenerateProgramContent() =>
@"#:project ../common/common.csproj

using Common;

var lines = Helpers.ReadInputFile();

";
