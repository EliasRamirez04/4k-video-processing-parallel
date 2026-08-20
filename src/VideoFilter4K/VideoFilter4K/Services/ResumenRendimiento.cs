namespace VideoFilter4K.Services;

public class ResumenRendimiento
{
    public static void ImprimirMetricas(long msSecuencial, long msParalelo, double speedup)
    {
        Console.WriteLine("\n================ RESUMEN DE RENDIMIENTO 4K ================");
        Console.WriteLine($"Procesamiento Secuencial : {msSecuencial} ms");
        Console.WriteLine($"Procesamiento Paralelo   : {msParalelo} ms");
        Console.WriteLine($"Aceleración (Speedup)    : {speedup:F2}x");
        Console.WriteLine("============================================================\n");
    }
}