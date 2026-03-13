using System;

namespace AtividadeCsharp.exemplos;

public static class DescontoProd
{
    public static void Executar()
    {
        Console.Write("Informe o valor original: ");
        decimal valor = decimal.Parse(Console.ReadLine()!);

        Console.Write("Informe o percentual de desconto: ");
        decimal percentual = decimal.Parse(Console.ReadLine()!);

        decimal valorComDesconto = valor * (1 - (percentual / 100));
        Console.WriteLine($"Valor final após desconto: R$ {valorComDesconto:F2}");
    }
}