# Sistema TOPAS — Control, Monitoreo y Registro de Datos

Suite de software e interfaz de hardware para la adquisición de datos, control, configuración y visualización de mediciones del analizador óptico de partículas en superficie **TOPAS** (Turnkey Instruments), orientada a estaciones de monitoreo ambiental y meteorológico.

---

## Acerca del equipo TOPAS

El sistema **TOPAS** es un analizador óptico de partículas llave en mano diseñado para el registro continuo de material particulado en superficie (partículas totales TSP y discriminación por tamaño en **PM10**, **PM2.5** y **PM1**), con soporte para variables meteorológicas y sensores auxiliares (velocidad y dirección del viento, contadores de tráfico, sensores de gas, sonómetros y filtro de referencia gravimétrica).

---

## Componentes del proyecto

* **Software de Control y Adquisición (`HMI-VS Topas` / Visual Basic .NET):** aplicación de escritorio para conexión serie, escaneo de puertos, lectura en tiempo real, descarga de datos almacenados, configuración de parámetros y calibración, envío manual de comandos y exportación de registros CSV.
* **Generación Automática de Gráficos (`Python`):** scripts para procesar los archivos de datos generados, construir series temporales de evolución de partículas (Totales, PM1, PM2.5 y PM10) y automatizar la generación de imágenes y su publicación.
* **Interfaz USB – RS232 (`Proteus`):** adaptador electrónico basado en **CH340** (`12 MHz`) para conectar el equipo a la PC vía USB y gestionar el enlace serie.

---

## Estructura del repositorio

* `HMI-VS Topas/` — Solución y código fuente en Visual Basic (`.sln`, `.vbproj`, `Form1.vb`, etc.).
* `Topas/Config/` — Archivos de configuración de la aplicación y formatos de fecha/hora (`Config.ini`, `CDGT.ini`, `FormatosFechaHora.txt`).
* `Topas/Python/Script/` — Scripts en Python para graficación y lanzamiento según modo de operación.
* `Topas/SalidaDatos/` y `Topas/SalidaImagenes/` — Directorios de salida para CSVs y gráficos generados.
* `Nota de instalacion.txt` — Notas de instalación y despliegue.

---

## Estado del desarrollo

* **Protocolo de comunicación:** decodificado mediante ingeniería inversa.
* **Software de control (VB):** versión beta desarrollada y en etapa de depuración.
* **Generador de gráficos (Python):** versión beta en fase de pruebas (con carga automática prevista hacia el servidor de la red Savernet vía SFTP).
* **Interfaz USB–RS232:** diseño esquemático y PCB validados en pruebas; fabricación en lote planificada.