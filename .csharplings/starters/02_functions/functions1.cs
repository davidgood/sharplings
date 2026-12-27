// The runner supplies the side length of a square.
// TODO: Fix the method so it returns the area. A side of 3 gives 9.
int side = int.Parse(Console.ReadLine()!);
Console.WriteLine(SquareArea(side));

static int SquareArea(int length)
{
    return length + length;
}
