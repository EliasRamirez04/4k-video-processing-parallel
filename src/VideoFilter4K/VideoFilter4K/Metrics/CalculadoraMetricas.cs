namespace VideoFilter4K.Metrics;

public class CalculadoraMetricas
{
    public static double CalcularSpeedup(long tiempoSecuencialMs, long tiempoParaleloMs)
    {
        return tiempoParaleloMs > 0 ? (double)tiempoSecuencialMs / tiempoParaleloMs : 1.0;
    }

    public static double CalcularEficiencia(double speedup, int numHilos)
    {
        return numHilos > 0 ? (speedup / numHilos) * 100.0 : 0;
    }

    public static double CalcularFps(long tiempoMs)
    {
        return tiempoMs > 0 ? 1000.0 / tiempoMs : 0;
    }
}