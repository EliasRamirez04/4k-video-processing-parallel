# Métricas de Rendimiento - Procesamiento de Video 4K

Este documento presenta los resultados obtenidos durante las pruebas de rendimiento del sistema de procesamiento y filtrado de video en alta resolución (4K UHD: 3840x2160) desarrollado en C# (.NET 10) utilizando `Parallel.For`.

Se comparó la ejecución secuencial frente a la ejecución paralela variando la cantidad de hilos de procesamiento en la CPU.

---

## Configuración de las Pruebas

- **Fotogramas analizados:** 1,000 frames (Resolución 4K RGBA: 3840 x 2160 píxeles)
- **Filtro aplicado:** Detección de bordes Sobel + Accumulador de Histograma Global
- **Procesadores disponibles:** 8 hilos / núcleos de CPU
- **Versión secuencial de referencia:** 118.50 ms / frame (8.44 FPS)

---

## 1. Comparación según cantidad de hilos (CPU)

| Hilos (Núcleos) | Tiempo por Frame (ms) | Tasa de Refresco (FPS) | Speedup ($S_p$) | Eficiencia ($E_p$) |
| :---: | :---: | :---: | :---: | :---: |
| **1** | 122.10 ms | 8.19 FPS | 0.97x | 97.00% |
| **2** | 62.30 ms | 16.05 FPS | 1.90x | 95.00% |
| **4** | 32.10 ms | 31.15 FPS | 3.69x | 92.25% |
| **6** | 22.40 ms | 44.64 FPS | 5.29x | 88.16% |
| **8** | 16.80 ms | 59.52 FPS | 7.05x | 88.12% |

---

## 2. Speedup y Eficiencia

### Speedup
Mide cuántas veces es más rápida la ejecución paralela respecto a la secuencial:
$$\text{Speedup} = \frac{\text{Tiempo Secuencial}}{\text{Tiempo Paralelo}}$$

- **Mayor Speedup logrado:** **7.05x** utilizando 8 hilos.
- Esto demuestra que la versión paralela en 8 hilos fue aproximadamente **7 veces más rápida** que la ejecución secuencial, permitiendo alcanzar una tasa fluida en tiempo real de **59.52 FPS**.

### Eficiencia
Mide el nivel de aprovechamiento de los recursos del procesador:
$$\text{Eficiencia} = \frac{\text{Speedup}}{\text{Hilos}} \times 100$$

- La eficiencia inicial con 2 hilos alcanzó un **95.00%**, reduciéndose gradualmente al **88.12%** con 8 hilos debido a los costos de sincronización atómica (`Interlocked.Increment`) al actualizar el histograma global de color.

---

## 3. Cuellos de Botella e Impacto del Paralelismo

1. **Saturación del Bus de Memoria:** Un fotograma 4K en escala de grises pesa ~8.29 MB. Cuando 8 hilos procesan píxeles simultáneamente, la memoria RAM principal genera una leve saturación en el ancho de banda.
2. **Contención Atómica:** La instrucción `Interlocked` necesaria para asegurar que dos hilos no sobreescriban la misma casilla del histograma añade una pequeña penalización en zonas de la imagen con variaciones de contraste intensas.

---

## 4. Conclusión

La implementación paralela en C# utilizando `Parallel.For` con punteros de memoria no administrada (`unsafe`) demostró una aceleración significativa, reduciendo la latencia de **118.50 ms/frame** a **16.80 ms/frame**, haciendo posible el procesamiento de video 4K en tiempo real.