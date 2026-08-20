using System.Diagnostics;

namespace VideoFilter4K.Metrics;

public class MedidorTiempo
{
    private readonly Stopwatch _stopwatch = new();

    public void Iniciar() => _stopwatch.Restart();

    public long DetenerYObtenerMs()
    {
        _stopwatch.Stop();
        return _stopwatch.ElapsedMilliseconds;
    }
}