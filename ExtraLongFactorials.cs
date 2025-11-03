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
using System.Numerics;

class Result
{

    /*
     * Complete the 'extraLongFactorials' function below.
     *
     * The function accepts INTEGER n as parameter.
     */

    public static void extraLongFactorials(int n)
    {
        if(n == 0)
        {
            Console.WriteLine(1);
        }
        BigInteger ans = 1;
        for (int i = 1; i <= n; i++)
        {
            ans = ans * i;
        }
        Console.WriteLine(ans);
        return;
    }

}

class Solution
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Enter number 0 < n < 101: ");
        int n = Convert.ToInt32(Console.ReadLine().Trim());

        Result.extraLongFactorials(n);
    }
}
