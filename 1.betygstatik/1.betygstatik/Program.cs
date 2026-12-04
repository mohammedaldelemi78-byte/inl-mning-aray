using System;
namespace betygstatik
{
    class Program
    {
        static void Main(string[] arges)
        {
            int[] resultat = new int[10];

            for (int i = 0; i < resultat.Length; i++)
            {
                do
                {
                    Console.WriteLine("Ange poäng för elev " + (i + 1) + ":");
                    resultat[i] = int.Parse(Console.ReadLine());

                    if (resultat[i] < 0 || resultat[i] > 100)
                    {
                        Console.WriteLine("Fel! Ange ett värde mellan 0 och 100.");
                    }

                } while (resultat[i] < 0 || resultat[i] > 100);
            }

            int summa = 0;
            int godkanda = 0;
            int hogsta = resultat[0];
            int lagsta = resultat[0];

            Console.WriteLine("\nAlla resultat:");

            for (int i = 0; i < resultat.Length; i++)
            {
                Console.WriteLine(resultat[i]);

                summa += resultat[i];

                if (resultat[i] >= 50)
                    godkanda++;

                if (resultat[i] > hogsta)
                    hogsta = resultat[i];

                if (resultat[i] < lagsta)
                    lagsta = resultat[i];
            }

            Console.WriteLine("Medelvärde: " + (double)summa / resultat.Length);
            Console.WriteLine("Minst 50 poäng: " + godkanda);
            Console.WriteLine("Högsta resultat: " + hogsta);
            Console.WriteLine("Lägsta resultat: " + lagsta);
        }
    }
}