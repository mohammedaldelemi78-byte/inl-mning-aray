using System;
namespace tempratur
{


    class Program
    {
        static void Main()
        {
            double[] temperatur = new double[14];

            for (int i = 0; i < temperatur.Length; i++)
            {
                Console.WriteLine("Ange temperatur dag " + (i + 1) + ":");
                temperatur[i] = double.Parse(Console.ReadLine());
            }

            double summa = 0;
            int underNoll = 0;
            double hogsta = temperatur[0];
            int hogstaDag = 1;

            for (int i = 0; i < temperatur.Length; i++)
            {
                Console.WriteLine("Dag " + (i + 1) + ": " + temperatur[i] + " grader");

                summa += temperatur[i];

                if (temperatur[i] < 0)
                    underNoll++;

                if (temperatur[i] > hogsta)
                {
                    hogsta = temperatur[i];
                    hogstaDag = i + 1;
                }
            }

            double medel = summa / temperatur.Length;

            Console.WriteLine("Medeltemperatur: " + medel);
            Console.WriteLine("Dagar under noll: " + underNoll);
            Console.WriteLine("Högsta temperatur: " + hogsta);
            Console.WriteLine("Högsta temperaturen var dag: " + hogstaDag);

            Console.WriteLine("Dagar minst 5 grader över medel:");

            for (int i = 0; i < temperatur.Length; i++)
            {
                if (temperatur[i] >= medel + 5)
                {
                    Console.WriteLine("Dag " + (i + 1) + ": " + temperatur[i]);
                }
            }
        }
    }
}
