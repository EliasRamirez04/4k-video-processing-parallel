namespace VideoFilter4K.Analizadores;

public class AnalizadorResolucion
{
    public static bool EsResolucion4K(int ancho, int alto)
    {
        return ancho == 3840 && alto == 2160;
    }
}