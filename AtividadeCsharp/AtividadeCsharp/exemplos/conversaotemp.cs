using System;

namespace AtividadeCsharp.exemplos;

public static class ConversaoTemp
{
    public static void Executar()
    {
        Console.WriteLine("Digite uma tempertura (celsius): ");
        int numero = int.Parse(Console.ReadLine()!);
        
        double fahrenheit = (numero*9/5) +32;
        Console.WriteLine($"Sua temperatura em  Fahrenheit é: {fahrenheit} " );
        
        double kelvin = (numero + 273.15);
        Console.WriteLine($"Sua temperatura em Kelvin é: {kelvin}");
    }
}