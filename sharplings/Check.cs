using System.Collections;
using System.Globalization;
using System.Runtime.CompilerServices;

/// <summary>The checks used at the end of each exercise. You don't need to change this file.</summary>
internal static class Check
{
    // The runner supplies these texts in the user's language.
    private static readonly string FailedFormat =
        Environment.GetEnvironmentVariable("SHARPLINGS_CHECK_FAILED") ?? "{0}\n{1}\n{2}";
    private static readonly string NoException =
        Environment.GetEnvironmentVariable("SHARPLINGS_CHECK_NO_EXCEPTION") ?? "";

    /// <summary>Passes if both values are equal. Collections are compared item by item.</summary>
    public static void Equal<T>(T expected, T actual, [CallerArgumentExpression(nameof(actual))] string code = "")
    {
        if (!Same(expected, actual)) Fail(code, Show(expected), Show(actual));
    }

    /// <summary>Passes if both sequences contain equal items in the same order.</summary>
    public static void Sequence<T>(IEnumerable<T>? expected, IEnumerable<T>? actual,
        [CallerArgumentExpression(nameof(actual))] string code = "")
    {
        if (!Same(expected, actual)) Fail(code, Show(expected), Show(actual));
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
        string actual = NoException;
        try { action(); }
        catch (T) { return; }
        catch (Exception e) { actual = e.GetType().Name; }
        Fail(code, typeof(T).Name, actual);
    }

    private static bool Same(object? expected, object? actual)
    {
        if (Equals(expected, actual)) return true;
        if (expected is string || actual is string) return false;
        if (expected is not IEnumerable first || actual is not IEnumerable second) return false;

        var left = first.Cast<object?>().ToList();
        var right = second.Cast<object?>().ToList();
        return left.Count == right.Count && left.Zip(right).All(pair => Same(pair.First, pair.Second));
    }

    private static void Fail(string code, string expected, string actual)
    {
        Console.Out.Flush();
        Console.Error.WriteLine(FailedFormat, code, expected, actual);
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
