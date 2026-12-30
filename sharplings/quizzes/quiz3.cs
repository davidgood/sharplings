namespace sharplings._quizzes;

public class quiz3
{
    // TODO: Make the report card support numeric and letter grades.
    record ReportCard(int Grade, string Name, int Age)
    {
        public string Print() => $"{Name} ({Age}) - achieved a grade of {Grade}";
    }

    public static void Main()
    {
        // Keep these checks intact.
        Check.Equal("Tom (12) - achieved a grade of 5", new ReportCard<int>(5, "Tom", 12).Print());
        Check.Equal("Gary (11) - achieved a grade of A+", new ReportCard<string>("A+", "Gary", 11).Print());
    }
}
