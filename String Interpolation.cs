using System;


namespace String_Interpolation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string FirstMame = "Ahmed";
            string LastName = "Samman";
            string Code = "107";


            string FullName = $"{FirstMame}, {LastName}, {Code}";
            Console.WriteLine(FullName);




            Console.ReadKey();
        }
    }
}
