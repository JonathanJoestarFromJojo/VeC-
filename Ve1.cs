using System;

class Program
{
    static void Main()
    {
        int[] vetor = new int[10];
        int soma = 0;

        Console.WriteLine("Digite 10 números inteiros:");

        for (int i = 0; i < vetor.Length; i++)
        {
            Console.Write($"Número {i + 1}: ");
            vetor[i] = int.Parse(Console.ReadLine());
            soma += vetor[i];
        }

        Console.WriteLine($"\nO somatório dos valores do vetor é: {soma}");
    }
}