using System;

class Program
{
    static void Main()
    {
        int[] vetor = new int[20];
        int pares = 0, impares = 0, maioresQue50 = 0, menoresQue7 = 0;

        Console.WriteLine("Digite 20 números inteiros:");

        for (int i = 0; i < vetor.Length; i++)
        {
            Console.Write($"Número {i + 1}: ");
            vetor[i] = int.Parse(Console.ReadLine());
            if (vetor[i] % 2 == 0)
                pares++;
            else
                impares++;

            if (vetor[i] > 50)
                maioresQue50++;

            if (vetor[i] < 7)
                menoresQue7++;
        }

        Console.WriteLine("\nResultados:");
        Console.WriteLine($"Quantidade de números pares: {pares}");
        Console.WriteLine($"Quantidade de números ímpares: {impares}");
        Console.WriteLine($"Quantidade de números maiores que 50: {maioresQue50}");
        Console.WriteLine($"Quantidade de números menores que 7: {menoresQue7}");
    }
}