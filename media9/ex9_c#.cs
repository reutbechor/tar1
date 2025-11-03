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
     * Complete the 'isValid' function below.
     *
     * The function is expected to return a STRING.
     * The function accepts STRING s as parameter.
     */

    public static string isValid(string s)
    {
        int count = 0;
        int check = 0;
        bool lessOne = false;
        char currentChar = s[0];
        for(int i = 0; i < s.Length; i++)
        {
            if(currentChar == s[i]) 
            {
                count++;
            }            
        }
        s = s.Replace(currentChar.ToString(), "");
        while(s.Length != 0)
        {
            check = 0;
            currentChar = s[0];
            for(int i = 0; i < s.Length; i++)
            {
                if(currentChar == s[i]) 
                {
                    check++;
                }            
            }
            if (check != count)
            {
                if (Math.Abs(check-count) == 1 && !lessOne)
                {
                    lessOne = true;
                } else if(check == 1  && !lessOne)
                {
                    lessOne = true; 
                }
                else return "NO";
            }
            s = s.Replace(currentChar.ToString(), "");
        }
        return "YES";
    }

}

class Solution
{
    public static void Main(string[] args)
    {
        TextWriter textWriter = new StreamWriter(@System.Environment.GetEnvironmentVariable("OUTPUT_PATH"), true);

        string s = Console.ReadLine();

        string result = Result.isValid(s);

        textWriter.WriteLine(result);

        textWriter.Flush();
        textWriter.Close();
    }
}
