using System;

class Program
{
    static void Main()
    {
        double[] salarios = new double[10];

        Console.WriteLine("Digite os salários dos 10 funcionários:");

        for (int i = 0; i < salarios.Length; i++)
        {
            Console.Write($"Salário do funcionário {i + 1}: ");
            salarios[i] = double.Parse(Console.ReadLine());
        }

        Console.WriteLine("\nSalários reajustados em 5%:");
        for (int i = 0; i < salarios.Length; i++)
        {
            salarios[i] = salarios[i] * 1.05; 
            Console.WriteLine($"Funcionário {i + 1}: R$ {salarios[i]:F2}");
        }
    }
}