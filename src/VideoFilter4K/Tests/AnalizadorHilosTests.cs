using Xunit;
using VideoFilter4K.Analizadores;

namespace Tests;

public class AnalizadorHilosTests
{
    [Fact]
    public void ObtenerHilosDisponibles_DebeSerMayorACero()
    {
        int hilos = AnalizadorHilos.ObtenerHilosDisponibles();
        Assert.True(hilos > 0);
    }
}