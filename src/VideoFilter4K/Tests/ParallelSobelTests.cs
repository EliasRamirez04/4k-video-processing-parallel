using Xunit;
using OpenCvSharp;
using VideoFilter4K.Services;

namespace Tests;

public class ParallelSobelTests
{
    [Fact]
    public void Process_DebeRetornarMismasDimensiones_EnFrame4K()
    {
        var filtro = new ProcesadorParalelo();
        using Mat inputFrame = new Mat(2160, 3840, MatType.CV_8UC1, Scalar.All(128));

        var (outputFrame, elapsedMs) = filtro.Process(inputFrame);

        Assert.NotNull(outputFrame);
        Assert.Equal(inputFrame.Width, outputFrame.Width);
        Assert.Equal(inputFrame.Height, outputFrame.Height);
    }

    [Fact]
    public void Process_DebeEjecutarseCorrectamente_EnFrameSecuencialYParalelo()
    {
        var secuencial = new ProcesadorSecuencial();
        var paralelo = new ProcesadorParalelo();
        using Mat inputFrame = new Mat(2160, 3840, MatType.CV_8UC1, Scalar.All(128));

        var (outSec, msSec) = secuencial.Process(inputFrame);
        var (outPar, msPar) = paralelo.Process(inputFrame);

        Assert.NotNull(outSec);
        Assert.NotNull(outPar);
        Assert.True(msPar >= 0);
        Assert.True(msSec >= 0);
    }
}