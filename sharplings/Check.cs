using System.Collections;
using System.Globalization;
using System.Runtime.CompilerServices;

/// <summary>The checks used at the end of each exercise. You don't need to change this file.</summary>
internal static class Check
{
    /// <summary>Passes if both values are equal.</summary>
    public static void Equal<T>(T expected, T actual, [CallerArgumentExpression(nameof(actual))] string code = "")
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual)) Fail(code, Show(expected), Show(actual));
    }

    /// <summary>Passes if both sequences contain equal items in the same order.</summary>
    public static void Sequence<T>(IEnumerable<T> expected, IEnumerable<T> actual,
        [CallerArgumentExpression(nameof(actual))] string code = "")
    {
        if (!expected.SequenceEqual(actual)) Fail(code, Show(expected), Show(actual));
    }

    /// <summary>Passes if the condition is true.</summary>
    public static void True(bool condition, [CallerArgumentExpression(nameof(condition))] string code = "")
    {
        if (!condition) Fail(code, "true", "false");
    }

    /// <summary>Passes if the action throws the given type of exception.</summary>
    public static void Throws<T>(Action action, [CallerArgumentExpression(nameof(action))] string code = "")
        where T : Exception
    {
        string actual = "no exception";
        try { action(); }
        catch (T) { return; }
        catch (Exception e) { actual = e.GetType().Name; }
        Fail(code, typeof(T).Name, actual);
    }

    private static void Fail(string code, string expected, string actual)
    {
        Console.Out.Flush();
        Console.Error.WriteLine($"Check failed: {code}");
        Console.Error.WriteLine($"  Expected: {expected}");
        Console.Error.WriteLine($"  Actual:   {actual}");
        Environment.Exit(1);
    }

    private static string Show(object? value) => value switch
    {
        null => "null",
        string text => $"\"{text}\"",
        char character => $"'{character}'",
        bool condition => condition ? "true" : "false",
        IEnumerable items => $"[{string.Join(", ", items.Cast<object?>().Select(Show))}]",
        IFormattable number => number.ToString(null, CultureInfo.InvariantCulture),
        _ => value.ToString() ?? ""
    };
}
