# 🧪 Pruebas Unitarias - Procesamiento Paralelo 4K

Las pruebas unitarias del proyecto se encuentran en este directorio y fueron desarrolladas utilizando **xUnit** para validar el correcto funcionamiento de los componentes analíticos, secuenciales y paralelos del sistema.

## 📋 Pruebas Implementadas

| Archivo | Descripción |
| :--- | :--- |
| **AnalizadorRendimientoTests.cs** | Verifica el cálculo correcto del Speedup comparando tiempos secuenciales y paralelos. |
| **AnalizadorHilosTests.cs** | Valida la obtención dinámica de los núcleos e hilos de procesamiento disponibles en el CPU. |
| **ProcesadorSecuencialTests.cs** | Comprueba el funcionamiento del procesador secuencial y la integridad de las dimensiones del frame 4K. |
| **ProcesadorParaleloTests.cs** | Verifica la ejecución del procesador paralelo aplicando concurrencia sobre los píxeles del video. |
| **ComparacionProcesadoresTests.cs** | Comprueba la consistencia de los resultados entre la versión secuencial y paralela. |

Todas las pruebas fueron ejecutadas satisfactoriamente, verificando la estabilidad y el rendimiento de la solución antes de la entrega final[cite: 1].