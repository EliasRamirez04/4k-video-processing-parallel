using OpenCvSharp;

namespace VideoFilter4K.Data;

public class CatalogoDatos
{
    public static Mat ObtenerFramePrueba4K()
    {
        // Genera una matriz 4K estándar en escala de grises para pruebas
        return new Mat(2160, 3840, MatType.CV_8UC1, Scalar.All(100));
    }
}