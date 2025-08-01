using System;


namespace String
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string S1 = "Ahmed Samman";
            Console.WriteLine(S1);
            Console.WriteLine(S1.Length);

            // This will takes 5 characters starting position 2
            Console.WriteLine(S1.Substring(2, 5));
            Console.WriteLine(S1.Substring(2));

            Console.WriteLine(S1.ToUpper());
            Console.WriteLine(S1.ToLower());
            Console.WriteLine(S1[2]);

            Console.WriteLine(S1.Insert(3, "kkkkk"));
            Console.WriteLine(S1.Replace("m", "*"));
            Console.WriteLine(S1.IndexOf("h")); //it search at first a character and return index of the char.

            Console.WriteLine(S1.Contains("z"));//it return bool True if a char is found or False if it not found.
            Console.WriteLine(S1.Contains("m"));

            Console.WriteLine(S1.LastIndexOf("S")); //if a char not found it will return -1 as a False
            Console.WriteLine(S1.LastIndexOf("s")); // return -1

            string S2 = "Ali,Ahmed,Khalid";
            string[] NameList = S2.Split(',');
            Console.WriteLine(NameList[0]);
            Console.WriteLine(NameList[1]);
            Console.WriteLine(NameList[2]);

            string S3 = "    Ahmed Samman    ";
            Console.WriteLine(S3.Trim());      //"Ahmed Samman"
            Console.WriteLine(S3.TrimStart()); //"Ahmed Samman    " 
            Console.WriteLine(S3.TrimEnd());   //"    Ahmed Samman" 


            Console.ReadKey();
        }
    }
}
