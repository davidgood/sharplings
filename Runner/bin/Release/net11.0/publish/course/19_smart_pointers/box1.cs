namespace csharplings._19_smart_pointers;

public class box1
{
    // TODO: Use a reference type for recursive nodes. Build empty and nonempty lists.
    record struct Node(int Value, Node? Next);
    static Node? Empty() => new Node(0, null);
    static Node? Pair() => null;

    public static void Main()
    {


        // Keep these checks intact.
        if (!(Empty() == null && Pair() is { Value: 1, Next: { Value: 2, Next: null } }))
            throw new Exception("Check failed: Empty() == null && Pair() is { Value: 1, Next: { Value: 2, Next: null } }");
    }
}
