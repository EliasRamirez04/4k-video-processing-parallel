namespace VideoFilter4K.Analizadores;

public class AnalizadorHilos
{
    public static int ObtenerHilosDisponibles()
    {
        return Environment.ProcessorCount;
    }

    public static double CalcularEficiencia(double speedup, int hilos)
    {
        return hilos > 0 ? (speedup / hilos) * 100.0 : 0;
    }
}