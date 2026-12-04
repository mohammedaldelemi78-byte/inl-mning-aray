using System;
namespace butikenförsäljning
{
    class Program
    {
        static void Main()
        {
            double[] forsäljning = new double[7];

            for (int i = 0; i < forsäljning.Length; i++)
            {
                Console.WriteLine("Ange försäljning dag " + (i + 1) + ":");
                forsäljning[i] = double.Parse(Console.ReadLine());
            }

            double summa = 0;
            double hogsta = forsäljning[0];
            int hogstaDag = 1;

            for (int i = 0; i < forsäljning.Length; i++)
            {
                Console.WriteLine("Dag " + (i + 1) + ": " + forsäljning[i] + " kr");

                summa += forsäljning[i];

                if (forsäljning[i] > hogsta)
                {
                    hogsta = forsäljning[i];
                    hogstaDag = i + 1;
                }
            }

            double medel = summa / forsäljning.Length;
            int overMedel = 0;

            for (int i = 0; i < forsäljning.Length; i++)
            {
                if (forsäljning[i] > medel)
                    overMedel++;
            }

            Console.WriteLine("Total försäljning: " + summa + " kr");
            Console.WriteLine("Genomsnitt per dag: " + medel + " kr");
            Console.WriteLine("Högsta försäljning var dag: " + hogstaDag);
            Console.WriteLine("Dagar över genomsnittet: " + overMedel);
        }
    }
}
