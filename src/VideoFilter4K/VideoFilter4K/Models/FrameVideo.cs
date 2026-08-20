namespace VideoFilter4K.Models;

public class FrameVideo
{
    public int NumeroFrame { get; set; }
    public int Ancho { get; set; }
    public int Alto { get; set; }
    public byte[] DatosPixels { get; set; } = Array.Empty<byte>();

    public FrameVideo(int numeroFrame, int ancho = 3840, int alto = 2160)
    {
        NumeroFrame = numeroFrame;
        Ancho = ancho;
        Alto = alto;
    }
}