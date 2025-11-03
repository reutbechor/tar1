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
        String noSpace = s.Replace(" ", "");
        int len = noSpace.Length;
        int rows = (int)Math.Floor(Math.Sqrt(len));
        int cols = (int)Math.Ceiling(Math.Sqrt(len));
        if (rows * cols < len)
        {
             rows++;   
        }
        char[,] arr = new char[rows, cols];
        for (int i = 0; i < rows * cols; i++)
        {
            if (i < noSpace.Length)
            {
                arr[i / cols, i % cols] = noSpace[i];
            }
            else
            {
                arr[i / cols, i % cols] = ' ';
            }
        }
        String re = "";
        for (int i = 0; i < cols; i++)
        {
            for (int j = 0; j < rows; j++)
            {
                if (arr[j, i] != '\0' && arr[j, i] != ' ')
                    re += arr[j, i];
            }
            re += " ";
        }
        return re.TrimEnd();
    }
}

class Solution
{
    public static void Main(string[] args)
    {
        TextWriter textWriter = new StreamWriter(@System.Environment.GetEnvironmentVariable("OUTPUT_PATH"), true);

        string s = Console.ReadLine();

        string result = Result.encryption(s);

        textWriter.WriteLine(result);

        textWriter.Flush();
        textWriter.Close();
    }
}
