using System;

namespace LoopProgram
{
    class Program
    {
        static void Main(string[] args)
        {
            for (int i = 0; i < 10; i++)
            {
                int j = 0; 
                while (j < i)
                {
                    Console.Write("*");
                    j++;
                }  if (j == i)
                {
                    Console.WriteLine();
                }
                Console.WriteLine();
            }
        }
    }
}