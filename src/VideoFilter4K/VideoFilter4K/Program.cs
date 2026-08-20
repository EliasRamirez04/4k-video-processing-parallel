using VideoFilter4K.Analizadores;
using VideoFilter4K.Generador;
using VideoFilter4K.Services;

Console.WriteLine("=== Procesamiento Paralelo de Video 4K (Sobel) ===");

var secuencial = new ProcesadorSecuencial();
var paralelo = new ProcesadorParalelo();
var evaluador = new EvaluadorFiltro(secuencial, paralelo);

// Ejecutar y medir tiempos
var (msSec, msPar, speedup) = evaluador.EvaluarFrame4K();

// Mostrar reporte estadístico detallado
AnalizadorEstadisticas.MostrarResumenGlobal(msSec, msPar, speedup);

// Exportar los resultados a CSV
string rutaCsv = "metricas_rendimiento.csv";
GeneradorCSV.ExportarMetricas(rutaCsv, msSec, msPar, speedup);