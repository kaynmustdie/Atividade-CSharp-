using System;

namespace AtividadeCsharp.exemplos;

public static class Mediaalunos
{
    public static void Executar()
    {
        Console.WriteLine("Digite a primeira nota:");
        double nota1 = double.Parse(Console.ReadLine());

        Console.WriteLine("Digite a segunda nota:");
        double nota2 = double.Parse(Console.ReadLine());

        double media = (nota1 + nota2) / 2;

        Console.WriteLine($"A média final é: {media:F2}");

        if (media >= 6.0)
        {
            Console.WriteLine("Aluno aprovado!");
        }
        else
        {
            Console.WriteLine("Aluno reprovado.");
        }
    }
}