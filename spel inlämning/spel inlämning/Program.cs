using System;
namespace spel
{


    class Program
    {
        static void Main()
        {
            int[] poang = new int[8];

            for (int i = 0; i < poang.Length; i++)
            {
                Console.WriteLine("Ange poäng för spelare " + (i + 1) + ":");
                poang[i] = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("\nPoäng innan sortering:");

            for (int i = 0; i < poang.Length; i++)
            {
                Console.WriteLine(poang[i]);
            }

            Array.Sort(poang);
            Array.Reverse(poang);

            Console.WriteLine("\nPoänglista efter sortering:");

            for (int i = 0; i < poang.Length; i++)
            {
                Console.WriteLine("Placering " + (i + 1) + ": " + poang[i]);
            }

            Console.WriteLine("\nDe tre högsta poängen:");

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine(poang[i]);
            }
        }
    }
}

