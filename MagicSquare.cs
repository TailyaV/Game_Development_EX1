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
using System.Linq;

class Result
{

    /*
     * Complete the 'formingMagicSquare' function below.
     *
     * The function is expected to return an INTEGER.
     * The function accepts 2D_INTEGER_ARRAY s as parameter.
     */
     
     static List<List<int>> MS1 = [[8,1,6], [3,5,7], [4,9,2]];
     static List<List<int>> MS2 = [[6,1,8], [7,5,3], [2,9,4]];
     static List<List<int>> MS3 = [[4,9,2], [3,5,7], [8,1,6]];
     static List<List<int>> MS4 = [[2,9,4], [7,5,3], [6,1,8]];
     static List<List<int>> MS5 = [[8,3,4], [1,5,9], [6,7,2]];
     static List<List<int>> MS6 = [[4,3,8], [9,5,1], [2,7,6]];
     static List<List<int>> MS7 = [[2,7,6], [9,5,1], [4,3,8]];
     static List<List<int>> MS8 = [[6,7,2], [1,5,9], [8,3,4]];

    public static int formingMagicSquare(List<List<int>> s)
    {
        int[] costVal = new int[8];
        costVal[0] = calculateCost(s, MS1);
        costVal[1] = calculateCost(s, MS2);
        costVal[2] = calculateCost(s, MS3);
        costVal[3] = calculateCost(s, MS4);
        costVal[4] = calculateCost(s, MS5);
        costVal[5] = calculateCost(s, MS6);
        costVal[6] = calculateCost(s, MS7);
        costVal[7] = calculateCost(s, MS8);
        int min = costVal.Min();
        return min;
    }
    
    public static int calculateCost(List<List<int>> givSq, List<List<int>> magSq)
    {
        int sum = 0;
        for(int i = 0; i < 3; i++)
        {
            for(int j = 0; j < 3; j++)
            {
                sum = sum + Math.Abs(givSq[i][j] - magSq[i][j]);
            }
        }
        return sum;
    }

}

class Solution
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Enter square 3X3");
        List<List<int>> s = new List<List<int>>();

        for (int i = 0; i < 3; i++)
        {
            s.Add(Console.ReadLine().TrimEnd().Split(' ').ToList().Select(sTemp => Convert.ToInt32(sTemp)).ToList());
        }

        int result = Result.formingMagicSquare(s);

        Console.WriteLine("The min price is: " + result);
    }
}
