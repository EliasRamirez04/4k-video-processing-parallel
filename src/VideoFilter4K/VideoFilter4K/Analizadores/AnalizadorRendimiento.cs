namespace VideoFilter4K.Analizadores;

public class AnalizadorRendimiento
{
    public static double CalcularSpeedup(long tiempoSecuencialMs, long tiempoParaleloMs)
    {
        return tiempoParaleloMs > 0 ? (double)tiempoSecuencialMs / tiempoParaleloMs : 1.0;
    }
}