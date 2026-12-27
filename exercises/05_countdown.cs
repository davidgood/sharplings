// The runner supplies a nonnegative starting number.
// TODO: Count down through 1, one number per line, then print Go!
// If the starting number is zero, print only Go!
int start = int.Parse(Console.ReadLine()!);
for (int i = start; i > 1; i--)
{
    Console.WriteLine(i);
}
Console.WriteLine("Go!");
