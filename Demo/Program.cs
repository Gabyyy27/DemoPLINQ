using System;
using System.Diagnostics;
using System.Linq;

class Program
{
    static void Main()
    {
        var numeros = Enumerable.Range(1, 100_000_000).ToList();
        Console.WriteLine("--- Iniciando prueba con 100 millones de datos ---\n");

        var sw = Stopwatch.StartNew();

        var secuencial = numeros
            .Where(n => Math.Sqrt(n) > 0)
            .Select(n => Math.Pow(n, 2))
            .ToList();

        sw.Stop();
        Console.WriteLine($"LINQ Secuencial tardó: {sw.ElapsedMilliseconds} ms");

        sw.Restart();

        var paralelo = numeros
            .AsParallel()
            .Where(n => Math.Sqrt(n) > 0)
            .Select(n => Math.Pow(n, 2))
            .ToList();

        sw.Stop();
        Console.WriteLine($"PLINQ Paralelo tardó:   {sw.ElapsedMilliseconds} ms");
        Console.ReadKey();
    }
}
