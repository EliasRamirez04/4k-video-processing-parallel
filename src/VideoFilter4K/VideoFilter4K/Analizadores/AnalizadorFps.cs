namespace VideoFilter4K.Analizadores;

public class AnalizadorFps
{
    public static double CalcularFps(long tiempoMs)
    {
        return tiempoMs > 0 ? 1000.0 / tiempoMs : 0;
    }
}