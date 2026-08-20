namespace VideoFilter4K.Models;

public class ResultadoProcesamiento
{
    public int NumeroFrame { get; set; }
    public long TiempoSecuencialMs { get; set; }
    public long TiempoParaleloMs { get; set; }
    public double Speedup => TiempoParaleloMs > 0 ? (double)TiempoSecuencialMs / TiempoParaleloMs : 1.0;
    public double FpsParalelo => TiempoParaleloMs > 0 ? 1000.0 / TiempoParaleloMs : 0;

    public ResultadoProcesamiento(int numeroFrame, long tiempoSecuencialMs, long tiempoParaleloMs)
    {
        NumeroFrame = numeroFrame;
        TiempoSecuencialMs = tiempoSecuencialMs;
        TiempoParaleloMs = tiempoParaleloMs;
    }
}