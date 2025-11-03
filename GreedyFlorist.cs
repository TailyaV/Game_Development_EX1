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

class Solution {

    // Complete the getMinimumCost function below.
    static int getMinimumCost(int k, int[] c) {
        Array.Sort(c);
        int price = 0;
        int len = c.Length;
        if (k >= len)
        {
            for (int i = 0; i < len; i++)
            {
                price = price + c[i];
            }
            return price;
        }
        int index = len - 1;
        int round = 1;
        int flowerNum = len;
        while(flowerNum > 0)
        {
            if (flowerNum >= k)
            {
                for (int i = 0; i < k && index >= 0; i++)
                {
                    price = price + round * c[index];
                    index--;
                    flowerNum--;
                }
                round++;
            }
            if(flowerNum < k)
            {
                for (int i = 0; i < flowerNum; i++)
                {
                    price = price + round * c[index];
                    index--;
                    if(index < 0) break;
                }
                flowerNum = 0;
            }
        }
        return price;
    }

    static void Main(string[] args) {
        Console.WriteLine("Enter n k, and then enter the flowers price: ");

        string[] nk = Console.ReadLine().Split(' ');

        int n = Convert.ToInt32(nk[0]);

        int k = Convert.ToInt32(nk[1]);

        int[] c = Array.ConvertAll(Console.ReadLine().Split(' '), cTemp => Convert.ToInt32(cTemp))
        ;
        int minimumCost = getMinimumCost(k, c);

        Console.WriteLine(minimumCost);
    }
}
