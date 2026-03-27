using System;

class Program
{
    static void Main()
    {
        int[] vetorA = new int[10];
        int[] vetorB = new int[10];
        int[] vetorSoma = new int[10];

        Console.WriteLine("Digite os 10 números do primeiro vetor:");
        for (int i = 0; i < vetorA.Length; i++)
        {
            Console.Write($"Vetor A - posição {i}: ");
            vetorA[i] = int.Parse(Console.ReadLine());
        }

        Console.WriteLine("\nDigite os 10 números do segundo vetor:");
        for (int i = 0; i < vetorB.Length; i++)
        {
            Console.Write($"Vetor B - posição {i}: ");
            vetorB[i] = int.Parse(Console.ReadLine());
        }
        for (int i = 0; i < vetorSoma.Length; i++)
        {
            vetorSoma[i] = vetorA[i] + vetorB[i];
        }

        Console.WriteLine("\nVetor resultante da soma:");
        for (int i = 0; i < vetorSoma.Length; i++)
        {
            Console.WriteLine($"Posição {i}: {vetorSoma[i]}");
        }
    }
}