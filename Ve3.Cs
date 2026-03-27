using System;

class Program
{
    static void Main()
    {
        int[] vetor = new int[8];

        Console.WriteLine("Digite 8 números inteiros:");

        for (int i = 0; i < vetor.Length; i++)
        {
            Console.Write($"Número {i + 1}: ");
            vetor[i] = int.Parse(Console.ReadLine());
        }

        Console.Write("\nDigite um número para verificar: ");
        int valor = int.Parse(Console.ReadLine());

        bool encontrado = false;

        for (int i = 0; i < vetor.Length; i++)
        {
            if (vetor[i] == valor)
            {
                Console.WriteLine($"O número {valor} foi encontrado na posição {i} do vetor.");
                encontrado = true;
                break; 
            }
        }

        if (!encontrado)
        {
            Console.WriteLine("O número não se encontra no vetor.");
        }
    }
}