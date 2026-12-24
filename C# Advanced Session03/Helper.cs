using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_Session03
{
   public static class Helper
    {
        public static void PrintList<T>(List<T> list)
        {
            foreach (T item in list)
            {
                Console.WriteLine(item);
            }
        }
        public static int? FirstAbove(List<int> grades, Func<int, bool> condition)
        {
            for (int i = 0; i < grades.Count; i++)
            {
                if (condition(grades[i]))
                {
                    return grades[i];   
                }
            }
            return null;
        }
        public static List<int> FilterGrades(List<int> grades, Func<int, bool> condition)
        {
            List<int> result = new List<int>();
            for (int i = 0; i < grades.Count; i++)
            {
                if (condition(grades[i]))
                {
                    result.Add(grades[i]); 
                    
                }
            }
            return result;
        }
        public static List<string> TransformGrades(List<int> grades, Func<int, string> transform)
        {
            List<string> result = new List<string>();
            foreach (int grade in grades)
            {
                result.Add(transform(grade));
            }
            return result;
        }
        public static void PrintDictionary<TKey, TValue>(SortedDictionary<TKey, TValue> pairs)
        {
            foreach (KeyValuePair<TKey, TValue> pair in pairs)
            {
                Console.WriteLine($"{pair.Key}={pair.Value}");
            }
        }

        public static void PrintSets<T>(HashSet<T> set)
        {
            foreach (T item in set)
            {
                Console.Write(item + " ");
            }

            Console.WriteLine();
        }
       public static void PrintQueue<T>(Queue<T> queue)
        {
            foreach (T item in queue)
            {
                Console.Write(item + " ");
            }

            Console.WriteLine();
        }
    }
}
