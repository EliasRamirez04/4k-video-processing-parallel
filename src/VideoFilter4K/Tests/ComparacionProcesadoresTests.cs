using Xunit;
using OpenCvSharp;
using VideoFilter4K.Services;

namespace Tests;

public class ComparacionProcesadoresTests
{
    [Fact]
    public void EvaluadorFiltro_DebeCalcularSpeedupValido()
    {
        var sec = new ProcesadorSecuencial();
        var par = new ProcesadorParalelo();
        var evaluador = new EvaluadorFiltro(sec, par);

        var (msSec, msPar, speedup) = evaluador.EvaluarFrame4K();

        Assert.True(msSec >= 0);
        Assert.True(msPar >= 0);
        Assert.True(speedup > 0);
    }
}