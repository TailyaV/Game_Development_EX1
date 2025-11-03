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
     * Complete the 'encryption' function below.
     *
     * The function is expected to return a STRING.
     * The function accepts STRING s as parameter.
     */

    public static string encryption(string s)
    {
        s = s.Replace(" ", "");
        char[] charArr = s.ToCharArray();
        int len = s.Length;
        double row = Math.Floor(Math.Sqrt(len));
        double col = Math.Ceiling(Math.Sqrt(len));
        if(row * col < len)
        {
            row = row + 1;
        }
        char[,] mat = new char[(int)row, (int)col];
        int k = 0;
        for (int i = 0; i < row && k < len; i++)
        {
            for (int j = 0; j < col && k < len; j++)
            {
                mat[i, j] = charArr[k];
                k++;
            }
        }
        List<char> ansArr = new List<char>();
        for (int i = 0; i < col; i++)
        {
            for (int j = 0; j < row; j++)
            {
                if(mat[j, i] != '\0')
                {
                 ansArr.Add(mat[j, i]);   
                }
            }
            ansArr.Add(' ');
        }
        string ans = new string(ansArr.ToArray());
        ans = ans.TrimEnd();
        return ans;
    }

}

class Solution
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Enter an English sentence up to 81 letters (no capital letters): ");

        string s = Console.ReadLine();

        string result = Result.encryption(s);

        Console.WriteLine(result);
    }
}
