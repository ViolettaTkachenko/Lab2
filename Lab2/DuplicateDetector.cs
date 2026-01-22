using System;
using System.Collections.Generic;
using System.Text;

namespace Lab2
{
    public static class DuplicateDetector
    {
        public static CustomHashSet FindDuplicates(string[] words)
        {
            CustomHashSet set = new CustomHashSet();
            CustomHashSet duplicates = new CustomHashSet();

            foreach (var word in words)
            {
                if (set.Contains(word))
                {
                    duplicates.Add(word);
                }
                else
                {
                    set.Add(word);
                }
            }
            return duplicates;
        }

        public static CustomHashSet FindCommonWords(string text1, string text2)
        {
            var words1 = text1.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var words2 = text2.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            CustomHashSet set1 = new CustomHashSet();
            CustomHashSet set2 = new CustomHashSet();

            foreach (var w in words1)
                set1.Add(w);

            foreach (var w in words2)
                set2.Add(w);

            return set1.Intersection(set2);
        }

        public static void CompareTexts(string text1, string text2)
        {
            var common = FindCommonWords(text1, text2);

            Console.WriteLine("Common words:");
            bool hasCommon = false;

            foreach (var word in common)
            {
                Console.WriteLine(word);
                hasCommon = true;
            }

            if (!hasCommon)
            {
                Console.WriteLine("No common words.");
            }
        }
    }
}
