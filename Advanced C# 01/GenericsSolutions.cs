using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced_C__01
{
    public static class GenericsSolutions
    {
        public static void BubbleSortOptimized(int[] arr)
        {
            int n = arr.Length;
            bool swapped;

            for (int i = 0; i < n - 1; i++)
            {
                swapped = false;
                for (int j = 0; j < n - 1 - i; j++)
                {
                    if (arr[i] > arr[j])
                    {
                        (arr[j], arr[j + 1]) = (arr[j + 1], arr[j]);
                        swapped = true;
                    }
                }
                if (!swapped)
                    break;
            }
        }

        public static void ReverseInPlace(ArrayList list)
        {
            int i = 0, j = list.Count - 1;
            while (i < j)
            {
                var temp = list[i];
                list[i] = list[j];
                list[j] = temp;
                i++;
                j--;
            }
        }

        public static List<int> GetEvenNumbers(List<int> list)
        {
            var result = new List<int>();
            foreach (var num in list)
                if (num % 2 == 0)
                    result.Add(num);
            return result;
        }
        public static int FirstNonRepeatedCharIndex(string s)
        {
            var freq = new Dictionary<char, int>();
            foreach (char c in s)
                freq[c] = freq.TryGetValue(c, out int count) ? count + 1 : 1;

            for (int i = 0; i < s.Length; i++)
                if (freq[s[i]] == 1)
                    return i;

            return -1;
        }
    }
}
