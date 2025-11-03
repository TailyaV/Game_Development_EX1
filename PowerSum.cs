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
     * Complete the 'powerSum' function below.
     *
     * The function is expected to return an INTEGER.
     * The function accepts following parameters:
     *  1. INTEGER X
     *  2. INTEGER N
     */

    public static int powerSum(int X, int N)
    {
        return recursive(X, 1, N);
    }

    public static int  recursive(int rem, int i, int N)
    {
        if (rem == 0) return 1;
        if (rem < 0) return 0;
        int p = (int)Math.Pow(i, N);
        if(p > rem) return 0;
        return recursive(rem - p ,i + 1, N) + recursive(rem, i + 1, N);
    }

}

class Solution
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Enter 0 < X < 1001 and 1 < N < 11: ");

        int X = Convert.ToInt32(Console.ReadLine().Trim());

        int N = Convert.ToInt32(Console.ReadLine().Trim());

        int result = Result.powerSum(X, N);

        Console.WriteLine(result);
    }
}
