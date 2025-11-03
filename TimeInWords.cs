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
     * Complete the 'timeInWords' function below.
     *
     * The function is expected to return a STRING.
     * The function accepts following parameters:
     *  1. INTEGER h
     *  2. INTEGER m
     */
    static string[] wordsArr = {"one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten", "eleven", "twelve", "thirteen", "fourteen", "quarter", "sixteen", "seventeen", "eighteen", "nineteen", "twenty",
    "twenty one", "twenty two", "twenty three", "twenty four", "twenty five", "twenty six", "twenty seven", "twenty eight", "twenty nine", "half"};
    public static string timeInWords(int h, int m)
    {
         string minutes = "";
        string conection = "";
        string hour = wordsArr[h - 1];
        string ans = "";
        if (m == 00)
        {
            minutes = "o' clock";
            return ans + hour + " " + minutes;
        }
        else if (m <= 30 && m > 0)
        {
            conection = "past ";
            minutes = wordsArr[m - 1];
        }
        else if (m < 60 && m > 30)
        {
            conection = "to ";
            minutes = wordsArr[59 - m];
            hour = wordsArr[h];
        }
               
        if (m == 15 || m == 30 || m == 45)
        {
            return ans + minutes + " " + conection + hour;
        }
        else if(m == 1){
            return ans + minutes + " " + "minute " + conection + hour;
        }
        return ans + minutes + " " + "minutes " + conection + hour;
    }

}

class Solution
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Enter hour number 0<H<13 and minuts number 00<M<59: ");

        int h = Convert.ToInt32(Console.ReadLine().Trim());

        int m = Convert.ToInt32(Console.ReadLine().Trim());

        string result = Result.timeInWords(h, m);

        Console.WriteLine("The time in words is: " + result);
    }
}
