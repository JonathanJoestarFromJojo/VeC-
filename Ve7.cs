using System;

class Program
{
    static void Main()
    {
        int[] vetor = new int[10];

        Console.WriteLine("Digite 10 números inteiros:");

        for (int i = 0; i < vetor.Length; i++)
        {
            Console.Write($"Número {i + 1}: ");
            vetor[i] = int.Parse(Console.ReadLine());
        }

        Console.WriteLine("\nVetor original:");
        for (int i = 0; i < vetor.Length; i++)
        {
            Console.Write(vetor[i] + " ");
        }
        for (int i = 0; i < vetor.Length / 2; i++)
        {
            int temp = vetor[i];
            vetor[i] = vetor[vetor.Length - 1 - i];
            vetor[vetor.Length - 1 - i] = temp;
        }

        Console.WriteLine("\n\nVetor após as trocas:");
        for (int i = 0; i < vetor.Length; i++)
        {
            Console.Write(vetor[i] + " ");
        }
    }
}