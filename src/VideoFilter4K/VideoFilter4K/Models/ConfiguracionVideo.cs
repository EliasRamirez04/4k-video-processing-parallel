namespace VideoFilter4K.Models;

public class ConfiguracionVideo
{
    public string RutaArchivo { get; set; } = string.Empty;
    public int ResolucionAncho { get; set; } = 3840;
    public int ResolucionAlto { get; set; } = 2160;
    public int TotalFrames { get; set; } = 100;
    public int HilosUtilizados { get; set; } = Environment.ProcessorCount;
}