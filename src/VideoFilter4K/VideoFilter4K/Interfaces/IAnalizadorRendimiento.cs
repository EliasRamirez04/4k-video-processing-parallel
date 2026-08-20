namespace VideoFilter4K.Interfaces;

public interface IAnalizadorRendimiento
{
    (long MsSecuencial, long MsParalelo, double Speedup) EvaluarFrame4K();
}