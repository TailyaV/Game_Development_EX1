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
     * Complete the 'absolutePermutation' function below.
     *
     * The function is expected to return an INTEGER_ARRAY.
     * The function accepts following parameters:
     *  1. INTEGER n
     *  2. INTEGER k
     */

    public static List<int> absolutePermutation(int n, int k)
    {
        List<int> res = new List<int>();
        if(k == 0)
        {
            for (int i = 0; i < n; i++)
                {
                    res.Add(i+1);
                }
            return res;
        }
        if (n % (2 * k) != 0)
        {
            return new List<int> { -1 };
        }
        int f = 2 * k;
        bool addK = true; //for -+k

        for (int i = 1; i <= n; i++)
        {
            if (addK)
            {
                res.Add(i + k);
            }
            else
            {
                res.Add(i - k);
            }
            if (i % k == 0)
            {
                addK = !addK;
            }
        }
        return res;
    }

}

class Solution
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Enter number of queries (no more then 10) and then enter N K: ");

        int t = Convert.ToInt32(Console.ReadLine().Trim());

        for (int tItr = 0; tItr < t; tItr++)
        {
            string[] firstMultipleInput = Console.ReadLine().TrimEnd().Split(' ');

            int n = Convert.ToInt32(firstMultipleInput[0]);

            int k = Convert.ToInt32(firstMultipleInput[1]);

            List<int> result = Result.absolutePermutation(n, k);

            Console.WriteLine(string.Join(" ", result));
        }
    }
}
