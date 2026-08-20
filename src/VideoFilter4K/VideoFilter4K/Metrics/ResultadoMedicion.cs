namespace VideoFilter4K.Metrics;

public class ResultadoMedicion
{
    public long TiempoSecuencialMs { get; set; }
    public long TiempoParaleloMs { get; set; }
    public double Speedup { get; set; }
    public double EficienciaPorcentaje { get; set; }
    public double FpsParalelo { get; set; }

    public ResultadoMedicion(long tiempoSecuencialMs, long tiempoParaleloMs, int hilos = 0)
    {
        int numHilos = hilos > 0 ? hilos : Environment.ProcessorCount;
        TiempoSecuencialMs = tiempoSecuencialMs;
        TiempoParaleloMs = tiempoParaleloMs;
        Speedup = CalculadoraMetricas.CalcularSpeedup(tiempoSecuencialMs, tiempoParaleloMs);
        EficienciaPorcentaje = CalculadoraMetricas.CalcularEficiencia(Speedup, numHilos);
        FpsParalelo = CalculadoraMetricas.CalcularFps(tiempoParaleloMs);
    }
}