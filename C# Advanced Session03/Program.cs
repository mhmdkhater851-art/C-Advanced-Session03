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

            #region Exercise 2
            SortedDictionary<int, string> leaderboard = new SortedDictionary<int, string>();
            leaderboard.Add(500,"Ahmed");
            leaderboard.Add(200,"Sara");
            leaderboard.Add(800,"Ali");
            leaderboard.Add(350,"Mona");
            Console.WriteLine();
            Console.WriteLine("=== All Entries ===");
            Helper.PrintDictionary(leaderboard);
            int firstKey = leaderboard.Keys.First();
            string firstValue = leaderboard.Values.First();
            Console.WriteLine($"First Key : {firstKey}");
            Console.WriteLine($"First Value : {firstValue}");
            Console.WriteLine();
            bool existScore = leaderboard.ContainsKey(500);
            Console.WriteLine($"Is there any score that equals 500? {existScore}");
            Console.WriteLine();
            string? player = leaderboard.GetValueOrDefault(999);
            if(player!=null)
            {
                Console.WriteLine($" There is player with score 999 his name is {player}");
            }
            else
            {
                Console.WriteLine("No player has a score of  999");
            }
            Console.WriteLine();
            leaderboard.Remove(200);
            Console.WriteLine("=== Updated List ===");
            Helper.PrintDictionary(leaderboard);
            Console.WriteLine();
            #endregion

            #region Exercise 3
            Dictionary<string, string> phoneBook = new Dictionary<string, string>();
            phoneBook.Add("Ahmed", "0100");
            phoneBook.Add("Sara", "0200");
            phoneBook.Add("Ali", "0300");
            phoneBook.Add("Mona", "0400");

            phoneBook["Omar"] = "0500";

            try
            {
                phoneBook.Add("Ahmed", "0999");  
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            Console.WriteLine();

            bool added = phoneBook.TryAdd("Ahmed", "0999");
            Console.WriteLine($"Adding Ahmed again succeeded? {added}");
            Console.WriteLine();
            if (phoneBook.ContainsKey("Khaled"))
            {
                Console.WriteLine($"Khaled's number: {phoneBook["Khaled"]}");
            }
            else
            {
                Console.WriteLine("Khaled not found in phone book.");
            }
            Console.WriteLine();

            string resultFallbacked = phoneBook.GetValueOrDefault("Khaled", "Not Found");
            Console.WriteLine($"Khaled's number (with fallback): {resultFallbacked}");
            Console.WriteLine();

            Console.WriteLine(string.Join(", ", phoneBook.Keys));
            Console.WriteLine(string.Join(", ", phoneBook.Values));
            Console.WriteLine();
            #endregion
        }
    }
}
