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
     * Complete the 'nonDivisibleSubset' function below.
     *
     * The function is expected to return an INTEGER.
     * The function accepts following parameters:
     *  1. INTEGER k
     *  2. INTEGER_ARRAY s
     */

    public static int nonDivisibleSubset(int k, List<int> s)
    {
        int res = 0;
        int[] rem = new int[k];
        for (int i = 0; i < s.Count; i++)
        {
            int mod = s[i] % k;
            rem[mod]++;
        }
        if(rem[0] >= 1){
            res = res + 1; // mod 0
        }
        for (int i = 1; i <= (k / 2); i++)
        {
            if (i * 2 == k && rem[i] > 1)
            {
                rem[i] = 1;
            }
            if((k - i) * 2 == k && rem[k - i] > 1)
            {
                rem[k - i] = 1;
            }
            int max = Math.Max(rem[i], rem[k - i]);
            res = res + max;
        }
        return res;
    }

}

class Solution
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Enter N arr length, and K <=100 division number, in a new line enter N numbers between 1 to 10^9 ");

        string[] firstMultipleInput = Console.ReadLine().TrimEnd().Split(' ');

        int n = Convert.ToInt32(firstMultipleInput[0]);

        int k = Convert.ToInt32(firstMultipleInput[1]);

        List<int> s = Console.ReadLine().TrimEnd().Split(' ').ToList().Select(sTemp => Convert.ToInt32(sTemp)).ToList();

        int result = Result.nonDivisibleSubset(k, s);

        Console.WriteLine("The longest non-division subset length is: " + result);
    }
}
