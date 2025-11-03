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
     * Complete the 'surfaceArea' function below.
     *
     * The function is expected to return an INTEGER.
     * The function accepts 2D_INTEGER_ARRAY A as parameter.
     */

    public static int surfaceArea(List<List<int>> A)
    {
        int price = 0;
        int r = A.Count;
        int c = A[0].Count;
        price = price + (r * c * 2);
        for (int i = 0; i < r; i++)
        {
            for (int j = 0; j < c; j++)
            {
                int h = A[i][j];
                if (i - 1 < 0)
                {
                    price = price + h;
                }
                if (i + 1 == r)
                {
                    price = price + h;
                }
                if (i - 1 >= 0)
                {
                    price = price + Math.Max((h - A[i - 1][j]), 0);
                }
                if (i + 1 < r)
                {
                    price = price + Math.Max((h - A[i + 1][j]), 0);
                }
                if (j - 1 < 0)
                {
                    price = price + h;
                }
                if (j + 1 == c)
                {
                    price = price + h;
                }
                if (j - 1 >= 0)
                {
                    price = price + Math.Max((h - A[i][j - 1]), 0);
                }
                if (j + 1 < c)
                {
                    price = price + Math.Max((h - A[i][j + 1]), 0);
                }
            }
        }
        return price;
    }

}

class Solution
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Enter 0 < row col < 101, and then enter the matrix 0 < Aij < 101 with spaces: ");

        string[] firstMultipleInput = Console.ReadLine().TrimEnd().Split(' ');

        int H = Convert.ToInt32(firstMultipleInput[0]);

        int W = Convert.ToInt32(firstMultipleInput[1]);

        List<List<int>> A = new List<List<int>>();

        for (int i = 0; i < H; i++)
        {
            A.Add(Console.ReadLine().TrimEnd().Split(' ').ToList().Select(ATemp => Convert.ToInt32(ATemp)).ToList());
        }

        int result = Result.surfaceArea(A);

        Console.WriteLine(result);
    }
}
