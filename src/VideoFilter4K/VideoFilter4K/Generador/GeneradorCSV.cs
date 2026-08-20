using System.IO;

namespace VideoFilter4K.Generador;

public class GeneradorCSV
{
    public static void ExportarMetricas(string rutaArchivo, long tiempoSecuencial, long tiempoParalelo, double speedup)
    {
        bool archivoExiste = File.Exists(rutaArchivo);

        using (StreamWriter writer = new StreamWriter(rutaArchivo, append: true))
        {
            if (!archivoExiste)
            {
                writer.WriteLine("Timestamp,TiempoSecuencialMs,TiempoParaleloMs,Speedup");
            }

            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            writer.WriteLine($"{timestamp},{tiempoSecuencial},{tiempoParalelo},{speedup:F2}");
        }

        Console.WriteLine($"\n[CSV] Métricas exportadas exitosamente a: {rutaArchivo}");
    }
}