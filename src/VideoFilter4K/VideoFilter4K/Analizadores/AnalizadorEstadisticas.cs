namespace VideoFilter4K.Analizadores;

public class AnalizadorEstadisticas
{
    public static void MostrarResumenGlobal(long msSec, long msPar, double speedup)
    {
        int hilos = AnalizadorHilos.ObtenerHilosDisponibles();
        double eficiencia = AnalizadorHilos.CalcularEficiencia(speedup, hilos);
        double fps = AnalizadorFps.CalcularFps(msPar);

        Console.WriteLine("\n[ANALIZADOR] === REPORTE ESTADÍSTICO DETALLADO ===");
        Console.WriteLine($"* Núcleos de CPU utilizados : {hilos}");
        Console.WriteLine($"* FPS Paralelo Estimados   : {fps:F2}");
        Console.WriteLine($"* Eficiencia Paralela      : {eficiencia:F2}%");
        Console.WriteLine("==================================================\n");
    }
}