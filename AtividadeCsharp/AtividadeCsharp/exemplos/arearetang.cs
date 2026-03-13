
using System;

namespace AtividadeCsharp.exemplos;

public static class Calculoretang
{
    public static void Executar()
    {
        Console.WriteLine("Digite sua a largura: ");
        int largura = int.Parse(Console.ReadLine()!);
        
        Console.WriteLine("Digite sua a altura: ");
        int altura = int.Parse(Console.ReadLine()!);

        double area = (largura*altura);
        Console.WriteLine($"Sua área é: {area}");
        }
    }