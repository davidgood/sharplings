// The runner supplies a countdown starting number.
// TODO: Add every number from start through 1 to the list, in descending order.
// For 3, print 3, 2, 1 on separate lines, then Go! For 0, print only Go!
int start = int.Parse(Console.ReadLine()!);
var countdown = new List<int>();
for (int i = start; i >= 1; i--)
{
    // Add the current number here.
}

foreach (int number in countdown)
{
    Console.WriteLine(number);
}
Console.WriteLine("Go!");
