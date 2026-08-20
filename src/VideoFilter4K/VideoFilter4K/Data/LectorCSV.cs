using System.IO;

namespace VideoFilter4K.Data;

public class LectorCSV
{
    public static void LeerArchivo(string ruta)
    {
        if (File.Exists(ruta))
        {
            var lineas = File.ReadAllLines(ruta);
            Console.WriteLine($"[LectorCSV] Se leyeron {lineas.Length} registros de métricas anteriores.");
        }
    }
}