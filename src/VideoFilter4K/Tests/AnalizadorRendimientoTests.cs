using Xunit;
using VideoFilter4K.Analizadores;

namespace Tests;

public class AnalizadorRendimientoTests
{
    [Fact]
    public void CalcularSpeedup_DebeRetornarValorEsperado()
    {
        long tiempoSec = 200;
        long tiempoPar = 50;

        double speedup = AnalizadorRendimiento.CalcularSpeedup(tiempoSec, tiempoPar);

        Assert.Equal(4.0, speedup);
    }
}