using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using System.Text;
using System;

class Result
{

    /*
     * Complete the 'almostSorted' function below.
     *
     * The function accepts INTEGER_ARRAY arr as parameter.
     */

    public static void almostSorted(List<int> arr)
    {
        List<int> sortArr = new List<int>(arr);
        sortArr.Sort();
        bool sorted = true;
        List<int> failier = new List<int>();
        for (int i = 0; i < arr.Count; i++)
        {
            if (arr[i] != sortArr[i])
            {
                sorted = false;
                failier.Add(i);
            }
        }
        if (sorted)
        {
            Console.WriteLine("yes");
            return;
        }
        if (failier.Count == 2)
        {
            int temp = arr[failier[0]];
            arr[failier[0]] = arr[failier[1]];
            arr[failier[1]] = temp;
            if (arr.SequenceEqual(sortArr))
            {
                Console.WriteLine("yes\nswap " + (failier[0] + 1) + " " + (failier[1] + 1));
                return;
            }
        }
        else if (failier.Count > 2)
        {
            arr.Reverse(failier[0], failier[failier.Count - 1] - failier[0] + 1);
            if (arr.SequenceEqual(sortArr))
            {
                Console.WriteLine("yes\nreverse " + (failier[0] + 1) + " " + (failier[failier.Count - 1] + 1));
                return;
            }
        }
            Console.WriteLine("no");
            return;
    }

}

class Solution
{
    public static void Main(string[] args)
    {
        int n = Convert.ToInt32(Console.ReadLine().Trim());

        List<int> arr = Console.ReadLine().TrimEnd().Split(' ').ToList().Select(arrTemp => Convert.ToInt32(arrTemp)).ToList();

        Result.almostSorted(arr);
    }
}
