using OpenCvSharp;
using VideoFilter4K.Interfaces;

namespace VideoFilter4K.Services;

public class EvaluadorFiltro : IAnalizadorRendimiento
{
    private readonly IProcesadorFiltro _secuencial;
    private readonly IProcesadorFiltro _paralelo;

    public EvaluadorFiltro(IProcesadorFiltro secuencial, IProcesadorFiltro paralelo)
    {
        _secuencial = secuencial;
        _paralelo = paralelo;
    }

    public (long MsSecuencial, long MsParalelo, double Speedup) EvaluarFrame4K()
    {
        using Mat framePrueba = new Mat(2160, 3840, MatType.CV_8UC1, Scalar.All(128));

        var (_, msSec) = _secuencial.Process(framePrueba);
        var (_, msPar) = _paralelo.Process(framePrueba);

        double speedup = msPar > 0 ? (double)msSec / msPar : 1.0;
        return (msSec, msPar, speedup);
    }
}