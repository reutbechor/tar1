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

    public static string timeInWords(int h, int m)
    {
        if (m == 0) 
        {
            return NumberToWords(h) + " " + "o' clock";
        }
        if (m == 1) 
        {
            return "one minute past " + NumberToWords(h);
        }
        if (1 < m && m < 30)
        {
            if (m != 15)
            {
                return NumberToWords(m) + " minutes past " + NumberToWords(h);
            } else
            {
                return  "quarter past " + NumberToWords(h); 
            }
        } else if (m != 30)
        {
            if (m != 45)
            {
                return NumberToWords(60 - m) + " minutes to " + NumberToWords(h + 1);
            } else if(m != 59)
            {
                return  "quarter to " + NumberToWords(h + 1); 
            } else 
            {
                return "one minute to " + NumberToWords(h + 1);
            }
        } else {
            return "half past " + NumberToWords(h);
        }

    }
    
    
    public static string NumberToWords(int num)
    {
        string[] words = {
            "zero", "one", "two", "three", "four", "five", "six", "seven",
            "eight", "nine", "ten", "eleven", "twelve", "thirteen", "fourteen",
            "fifteen", "sixteen", "seventeen", "eighteen", "nineteen", "twenty",
            "twenty one", "twenty two", "twenty three", "twenty four", "twenty five",
            "twenty six", "twenty seven", "twenty eight", "twenty nine", "thirty"
        };
        return words[num];
    }

}

class Solution
{
    public static void Main(string[] args)
    {
        TextWriter textWriter = new StreamWriter(@System.Environment.GetEnvironmentVariable("OUTPUT_PATH"), true);

        int h = Convert.ToInt32(Console.ReadLine().Trim());

        int m = Convert.ToInt32(Console.ReadLine().Trim());

        string result = Result.timeInWords(h, m);

        textWriter.WriteLine(result);

        textWriter.Flush();
        textWriter.Close();
    }
}
