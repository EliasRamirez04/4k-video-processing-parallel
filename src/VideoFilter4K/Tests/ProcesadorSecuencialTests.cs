using Xunit;
using OpenCvSharp;
using VideoFilter4K.Services;

namespace Tests;

public class ProcesadorSecuencialTests
{
    [Fact]
    public void Process_DebeMantenerDimensiones_EnSecuencial()
    {
        var procesador = new ProcesadorSecuencial();
        using Mat frame = new Mat(2160, 3840, MatType.CV_8UC1, Scalar.All(100));

        var (resultado, ms) = procesador.Process(frame);

        Assert.NotNull(resultado);
        Assert.Equal(3840, resultado.Width);
        Assert.Equal(2160, resultado.Height);
        Assert.True(ms >= 0);
    }
}