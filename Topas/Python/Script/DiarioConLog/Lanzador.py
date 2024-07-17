# -*- coding: utf-8 -*-
"""
Created on Wed May 29 12:58:21 2024

@author: Demasi, Maximiliano David.
"""

import os
import re
from datetime import datetime, timedelta
import subprocess

def procesar_archivos(directorio):
    patron = r"\d{4}-\d{2}-\d{2}-Datos-T\d{4}\.csv"
    archivos = []

    archivos_csv = [f for f in os.listdir(directorio) if f.endswith('.csv')]

    for archivo in archivos_csv:
        if re.match(patron, archivo):
            archivos.append(archivo)

    # Ordenar los archivos por fecha
    archivos.sort(key=lambda x: datetime.strptime(obtener_fecha(x), "%Y-%m-%d"))

    return archivos

def obtener_fecha(nombre_archivo):
    patron_fecha = r"\d{4}-\d{2}-\d{2}"
    coincidencia = re.search(patron_fecha, nombre_archivo)
    return coincidencia.group(0)

def obtener_hora_final(archivo):
    with open(archivo, 'r') as file:
        lines = file.readlines()
        ultima_linea = lines[-1]
        # Asumimos que el formato de la línea es algo así como: "07/02/2018;23:00:00;15;8;4;2;25;12;6;3"
        ultima_hora = ultima_linea.split(';')[1]
        return ultima_hora.strip()

def registrar_periodo(fecha_inicio, fecha_fin, archivo_log):
    with open(archivo_log, 'a') as log:
        log.write(f"Periodo procesado: {fecha_inicio} - {fecha_fin}\n")

def verificar_periodo_procesado(fecha_inicio, fecha_fin, archivo_log):
    if not os.path.exists(archivo_log):
        return False
    with open(archivo_log, 'r') as log:
        for linea in log:
            if f"{fecha_inicio} - {fecha_fin}" in linea:
                return True
    return False

def main():
    # Estación y directorios (estos pueden ser fijos o parametrizables)
    estacion = "TNT1248"
    dir_entrada = r"E:\Trabajo\TOPAS\bin\Debug\SalidaDatos"
    dir_salida = r"E:\Trabajo\TOPAS\bin\Debug\SalidaImagenes"
    archivo_log = "periodos_procesados.log"
      
    # Crear el archivo de registro si no existe
    if not os.path.exists(archivo_log):
        open(archivo_log, 'w').close()

    # Declarar listas para almacenar fechas de inicio y fin de períodos
    fechas_inicio = []
    fechas_fin = []

    # Llamar a la función para procesar los archivos y obtener la lista ordenada
    archivos_ordenados = procesar_archivos(dir_entrada)

    # Definir el periodo en días
    periodo = 2  # Por ejemplo, un periodo de 7 días

    # Calcular los intervalos de tiempo de acuerdo con el periodo
    fecha_inicial = datetime.strptime(obtener_fecha(archivos_ordenados[0]), "%Y-%m-%d")
    fecha_final = fecha_inicial + timedelta(days=periodo - 1)

    for archivo in archivos_ordenados:
        fecha_archivo = datetime.strptime(obtener_fecha(archivo), "%Y-%m-%d")

        # Si la fecha del archivo supera la fecha final del periodo actual,
        # entonces comenzamos un nuevo periodo
        if fecha_archivo > fecha_final:
            fechas_inicio.append(fecha_inicial)
            fechas_fin.append(fecha_final)

            # Establecer una nueva fecha inicial y final para el próximo periodo
            fecha_inicial = fecha_archivo
            fecha_final = fecha_inicial + timedelta(days=periodo - 1)

    # Agregar el último periodo
    fechas_inicio.append(fecha_inicial)
    fechas_fin.append(fecha_final)

    # Verificar si estamos en el último período
    ultimo_periodo = len(fechas_inicio) - 1
    
    graficar_incompletos=True
    
    hora_final = "23:59:59"
    
    for i, (fecha_inicio, fecha_fin) in enumerate(zip(fechas_inicio, fechas_fin)):
        archivos_periodo = [archivo for archivo in archivos_ordenados if fecha_inicio <= datetime.strptime(obtener_fecha(archivo), "%Y-%m-%d") <= fecha_fin]
        
        if i == ultimo_periodo and (not graficar_incompletos and len(archivos_periodo) < periodo):
            continue

        if archivos_periodo:
            fecha_final = datetime.strptime(obtener_fecha(archivos_periodo[-1]), "%Y-%m-%d")
            hora_final = obtener_hora_final(os.path.join(dir_entrada, archivos_periodo[-1]))
            fecha_fin = fecha_final
        else:
            fecha_fin = fecha_inicio
            hora_final = "23:59:59"

        # Verificar si el periodo ya ha sido procesado antes de procesarlo nuevamente
        if not verificar_periodo_procesado(fecha_inicio, fecha_fin, archivo_log):
            subprocess.run([
                "python", "graficar.py",
                "--fecha_desde", fecha_inicio.strftime("%d-%m-%Y"),
                "--hora_desde", "00:00:00",
                "--fecha_hasta", fecha_fin.strftime("%d-%m-%Y"),
                "--hora_hasta", hora_final,
                "--estacion", estacion,
                "--dir_entrada", dir_entrada,
                "--dir_salida", dir_salida
            ], check=True)
            # Registrar el periodo procesado
        if not (len(archivos_periodo) < periodo):
            registrar_periodo(fecha_inicio, fecha_fin, archivo_log)

if __name__ == "__main__":
    main()  # Puedes cambiar este valor a False si no deseas graficar períodos incompletos