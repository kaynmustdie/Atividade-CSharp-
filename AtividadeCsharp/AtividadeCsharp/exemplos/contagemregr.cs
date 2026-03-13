using System;

namespace AtividadeCsharp.exemplos;

public static class ContagemRegr
{
    public static void Executar()
    {
        int segundos= 10; //tempo de contagem     
        for ( int i = segundos; i >= 0; i--)
        {
            Console.Clear();
            Console.WriteLine($"Tempo restante: {i} segundos!");
            Thread.Sleep(1000); //aguarda mil milessegundos ( 1 segundo)
        }
        Console.WriteLine("Tempo esgotado!!!");
    }
}