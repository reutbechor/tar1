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
     * Complete the 'counterGame' function below.
     *
     * The function is expected to return a STRING.
     * The function accepts LONG_INTEGER n as parameter.
     */

    public static string counterGame(long n)
    {
        long n1 = 0;
        int turn = 0;
        while(n != 1) 
        {
            n1 = findn2(n);
            if(n1 == n) 
            {
                n/=2;
            } else
            {
                n -= n1;
            }
            turn++;
        }
        if(turn % 2 == 1)
        {
            return "Louise";
        }
        else 
        {
            return "Richard";
        }

    }
    public static long findn2(long n)
    {
        long n1 = 1; 
        long n2 = 2;
        while(!(n1 <= n && n2 > n))
        {
            n1*=2;
            n2*=2;
        }
        return n1;
    }

}

class Solution
{
    public static void Main(string[] args)
    {
        TextWriter textWriter = new StreamWriter(@System.Environment.GetEnvironmentVariable("OUTPUT_PATH"), true);

        int t = Convert.ToInt32(Console.ReadLine().Trim());

        for (int tItr = 0; tItr < t; tItr++)
        {
            long n = Convert.ToInt64(Console.ReadLine().Trim());

            string result = Result.counterGame(n);

            textWriter.WriteLine(result);
        }

        textWriter.Flush();
        textWriter.Close();
    }
}
