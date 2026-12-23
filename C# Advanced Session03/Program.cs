namespace C__Advanced_Session03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Exercise 1
            List<int> grades = [85, 92, 78, 95, 88, 70, 100, 65];
            Console.WriteLine("=== Grades ===");
            Helper.PrintList(grades);
            Console.WriteLine();
            Console.WriteLine($"The Grades Count : {grades.Count}");
            Console.WriteLine($"The First Grade : {grades[0]}");
            Console.WriteLine($"The Last Grade : {grades[grades.Count-1]}");
            Console.WriteLine();
            Console.WriteLine("=== Grades After Sorting ===");
            grades.Sort();
            Helper.PrintList(grades);
            Console.WriteLine();
            int? result = Helper.FirstAbove(grades, g => g > 90);
            if (result != null)
            {
                Console.WriteLine($"First grade above 90: {result}");
            }
            else
            {
                Console.WriteLine("No grade above 90 found.");
            }
            Console.WriteLine();

            List<int> failingGrades = Helper.FilterGrades(grades, p => p < 75);
            Console.WriteLine("=== Failing Grades ===");
            Helper.PrintList(failingGrades);

            int removedCount = grades.RemoveAll(g => g < 75);
            Console.WriteLine($"Number of failed grades that were deleted {removedCount}");
            Console.WriteLine();
            bool exists = grades.Contains(100);
            Console.WriteLine($"Is there any grade that equals 100? {exists}");
            Console.WriteLine();
            Console.WriteLine("=== Transformed Grades ===");
            List<string> gradeLabels = Helper.TransformGrades(grades, grade => $"Grade: {grade}");
            Helper.PrintList(gradeLabels);


            #endregion
        }
    }
}
