using System.Numerics;
using System.Runtime.CompilerServices;

namespace Common;

public static class Helpers
{
    // Inputs live next to the calling source file: Day01.cs -> Day01.input.txt (or Day01.<name>.txt)
    public static string GetInputPath(string name = "input", [CallerFilePath] string sourceFile = "")
        => Path.ChangeExtension(sourceFile, $".{name}.txt");

    public static StreamReader OpenInput(string name = "input", [CallerFilePath] string sourceFile = "")
        => new(GetInputPath(name, sourceFile));

    public static List<string> ReadInputFile(string name = "input", [CallerFilePath] string sourceFile = "")
    {
        using var file = OpenInput(name, sourceFile);

        List<string> lines = [];

        while (file.ReadLine() is string line)
        {
            lines.Add(line);
        }

        return lines;
    }


    public static T LeastCommonMultiple<T>(IEnumerable<T> a) where T : INumber<T>
        => LcmGcdInternal(a, (a, b) => LeastCommonMultiple(a, b));

    public static T GreatestCommonDivisor<T>(IEnumerable<T> a) where T : INumber<T>
        => LcmGcdInternal(a, (a, b) => GreatestCommonDivisor(a, b));


    private static T LcmGcdInternal<T>(IEnumerable<T> a, Func<T, T, T> f) where T : INumber<T>
    {
        var stack = new Stack<T>(a);

        if (stack.Count == 0) throw new ArgumentException("Empty collection", nameof(a));
        while (stack.Count > 1) stack.Push(f(stack.Pop(), stack.Pop()));

        return stack.Pop();
    }


    public static T LeastCommonMultiple<T>(T a, T b) where T : INumber<T> => a * b / GreatestCommonDivisor(a, b);

    public static T GreatestCommonDivisor<T>(T a, T b) where T : INumber<T>
    {
        while (b != T.Zero)
        {
            var temp = b;
            b = a % b;
            a = temp;
        }

        return a;
    }


    public static IEnumerable<T> GetDivisors<T>(T n) where T : IBinaryInteger<T>
    {
        var limit = double.ConvertToInteger<T>(Math.Sqrt(Convert.ToDouble(n)));

        for (T i = T.One; i <= limit; i++)
        {
            if (n % i == T.Zero)
            {
                yield return i;
                var other = n / i;
                if (other != i)
                {
                    yield return other;
                }
            }
        }
    }


    public static IEnumerable<int> IndexesOf<T>(this IEnumerable<T> source, T value)
    {
        for (int i = 0; i < source.Count(); i++)
        {
            if (EqualityComparer<T>.Default.Equals(source.ElementAt(i), value))
            {
                yield return i;
            }
        }
    }

    public static T GetOrCreate<T, U>(this IDictionary<U, T> dict, U key)
        where T : new()
        where U : notnull
    {
        if (!dict.TryGetValue(key, out var value)) { value = new T(); dict[key] = value; }
        return value;
    }
}