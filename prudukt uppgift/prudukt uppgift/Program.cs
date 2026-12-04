using System;
namespace prudukt
{
    class Program
    {
        static void Main()
        {
            int[] artikelnummer = { 1045, 2080, 3012, 4055, 5021, 6088, 7090, 8015 };

            Console.WriteLine("Ange artikelnummer att söka efter:");
            int sok = int.Parse(Console.ReadLine());

            bool hittad = false;

            for (int i = 0; i < artikelnummer.Length; i++)
            {
                if (artikelnummer[i] == sok)
                {
                    Console.WriteLine("Produkten hittades på position " + (i + 1));
                    hittad = true;
                    break;
                }
            }

            if (hittad == false)
            {
                Console.WriteLine("Produkten finns inte i lagret.");
            }
        }
    }
}
