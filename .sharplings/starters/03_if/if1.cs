// The runner supplies a score from 0 to 100.
// TODO: Print Pass for scores of 70 or more and Retry otherwise.
int score = int.Parse(Console.ReadLine()!);
if (score > 70)
{
    Console.WriteLine("Pass");
}
else
{
    Console.WriteLine("Retry");
}
