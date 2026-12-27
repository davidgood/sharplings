namespace csharplings._19_smart_pointers;

public class rc1
{
    // TODO: Make eight planets share the same Sun instance.
    class Sun { }
    record Planet(int Id, Sun Star);

    public static void Main()
    {
        var sun = new Sun();
        var planets = Enumerable.Range(1, 8).Select(i => new Planet(i, new Sun())).ToArray();

        // Keep these checks intact.
        if (!(planets.Count(p => ReferenceEquals(p.Star, sun)) == 8))
            throw new Exception("Check failed: planets.Count(p => ReferenceEquals(p.Star, sun)) == 8");
    }
}
