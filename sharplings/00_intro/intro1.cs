namespace sharplings._00_intro;

public class Program
{
    public static void Main()
    {
      var sharplings = """
                        ____    _                              _   _                       
                       / ___|  | |__     __ _   _ __   _ __   | | (_)  _ __     __ _   ___ 
                       \___ \  | '_ \   / _` | | '__| | '_ \  | | | | | '_ \   / _` | / __|
                        ___) | | | | | | (_| | | |    | |_) | | | | | | | | | | (_| | \__ \
                       |____/  |_| |_|  \__,_| |_|    | .__/  |_| |_| |_| |_|  \__, | |___/
                                                      |_|                      |___/      
                       """;

      Console.WriteLine(sharplings);
      Console.WriteLine();
      Console.WriteLine("This exercise compiles successfully. The remaining exercises contain a compiler");
      Console.WriteLine("or logic error. The central concept behind sharplings is to fix these errors and");
      Console.WriteLine("solve the exercises. Good luck!");
      Console.WriteLine();
      Console.WriteLine("The file of this exercise is `00_intro/intro1.cs`. Have a look!");
      Console.WriteLine("The current exercise path will always be shown under the progress bar.");
      Console.WriteLine("Open that file in your editor. Press n here when ready.");
    }
}
