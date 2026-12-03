# Advent of Code

Each day is a [file-based app](https://learn.microsoft.com/dotnet/core/sdk/file-based-apps) at `<year>/DayNN.cs`
with its puzzle input next to it as `DayNN.input.txt` (git-ignored). Days that need more than one source file
pull their helpers in from `<year>/DayNN/` with `#:include`. 2019 is F# and uses `DayNN.fsx` scripts.

Requires .NET SDK 11 or newer (`#:include`).

```
dotnet run 2026/Day01.cs     # C# day
dotnet fsi 2019/Day01.fsx    # F# day (2019)
```

Shared helpers live in `common/` and are referenced from days with `#:project ../common/common.csproj`.
`Helpers.ReadInputFile()` / `Helpers.OpenInput()` read the input next to the calling source file, regardless of the working directory.

## Tools

Contains various tools used for managing projects and files.

### generate-files

Creates files for the provided year and day (`<year>/Day<day>.cs` and `<year>/Day<day>.input.txt`).
The tool can be invoked in several ways:

- Run it through VS Code:
  1. Open Command Pallette with `Ctrl+Shift+P`.
  2. Choose `Tasks: Run Task`, then select `Generate day files`.
  3. Enter the year and day when prompted.

- Run it with `dotnet run`:

```
dotnet run --project tools/generate-files -- --year 2026 --day 1
```

- Generate an executable with `dotnet publish`. The tool can then be run directly through terminal.
The provided publish profile copies the generated executable to repository root:

```
dotnet publish tools/generate-files -p:PublishProfile=FolderProfile
./generate-files.exe --year 2026 --day 1
```

# Notes

This repository is based on a privated repository I previously used for Advent of Code.
It was privated for a couple of reasons:
- Full inputs were commited to it.
- It used a solution per year layout.

Previous solutions should still be valid, although I have not tested every single one of them.