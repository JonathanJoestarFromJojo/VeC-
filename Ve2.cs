using System;

class Program
{
    static void Main()
    {
        int[] vetor = new int[15];

        Console.WriteLine("Digite 15 números inteiros:");

        for (int i = 0; i < vetor.Length; i++)
        {
            Console.Write($"Número {i + 1}: ");
            vetor[i] = int.Parse(Console.ReadLine());
        }

        Console.WriteLine("\nNúmeros positivos no vetor:");
        for (int i = 0; i < vetor.Length; i++)
        {
            if (vetor[i] > 0)
            {
                Console.WriteLine(vetor[i]);
            }
        }
    }
}