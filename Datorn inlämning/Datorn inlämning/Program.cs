using System;
namespace datorn
{
    class Program
    {
        static void Main()
        {
            int[] minne = new int[6];

            for (int i = 0; i < minne.Length; i++)
            {
                do
                {
                    Console.WriteLine("Ange minnesanvändning för dator " + (i + 1) + ":");
                    minne[i] = int.Parse(Console.ReadLine());

                    if (minne[i] < 0 || minne[i] > 100)
                    {
                        Console.WriteLine("Ange ett värde mellan 0 och 100.");
                    }

                } while (minne[i] < 0 || minne[i] > 100);
            }

            int summa = 0;
            int hogAnvandning = 0;

            for (int i = 0; i < minne.Length; i++)
            {
                Console.WriteLine("Dator " + (i + 1) + ": " + minne[i] + "%");

                summa += minne[i];

                if (minne[i] > 80)
                {
                    Console.WriteLine("Hög minnesanvändning");
                    hogAnvandning++;
                }
            }

            double medel = (double)summa / minne.Length;

            Console.WriteLine("Genomsnittlig minnesanvändning: " + medel + "%");
            Console.WriteLine("Datorer över 80%: " + hogAnvandning);
        }
    }
}
