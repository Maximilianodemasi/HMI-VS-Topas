# -*- coding: utf-8 -*-
"""
Created on Wed May 29 12:58:21 2024

@author: Demasi, Maximiliano David.
"""

import os
import re
import pandas as pd
import matplotlib.pyplot as plt
import matplotlib.dates as mdates
import datetime
import argparse

# Función para cargar los datos desde los archivos CSV en un directorio
def cargar_datos_directorio(dir_entrada, tipos_particulas, num_dias):
    frames = []
    archivos_csv = [f for f in os.listdir(dir_entrada) if f.endswith('.csv')]
    archivos_csv.sort(reverse=True)  # Ordenar archivos por fecha descendente
    
    for archivo in archivos_csv[:num_dias]:  # Tomar solo los últimos num_dias archivos
        df = pd.read_csv(os.path.join(dir_entrada, archivo), sep=';')
        
        # Verificar qué partículas están presentes en el encabezado del archivo
        presentes = [col for col in tipos_particulas if col in df.columns]
        
        # Convertir las columnas de fecha y hora a un solo datetime
        df['Fecha_Hora'] = pd.to_datetime(df['Fecha (DD/MM/AAAA)'] + ' ' + df['Hora (HH:MM:SS)'], format='%d/%m/%Y %H:%M:%S')
        
        # Si al menos una partícula está presente, agregar el DataFrame al marco
        if presentes:
            frames.append(df)
        else:
            print(f"El archivo '{archivo}' no contiene ninguna de las partículas necesarias. Saltando este archivo.")
    
    return pd.concat(frames)

# Función para graficar los datos
def graficar_datos(df, tipos_particulas, estacion, dir_salida, fecha_inicio, fecha_fin):
    plt.figure(figsize=(12, 6))
    colores = {
        'Partículas Totales (ug/m^3)': 'navy',
        'Partículas PM10 (ug/m^3)': 'blue',
        'Partículas PM2.5 (ug/m^3)': 'dodgerblue',
        'Partículas PM1 (ug/m^3)': 'lightblue',
        'Prom. Partículas Totales (ug/m^3)': 'darkblue',
        'Prom. Partículas PM10 (ug/m^3)': 'royalblue',
        'Prom. Partículas PM2.5 (ug/m^3)': 'deepskyblue',
        'Prom. Partículas PM1 (ug/m^3)': 'skyblue'
    }
    
    for tipo_particula in tipos_particulas:
        if tipo_particula in df.columns:
            # Ordenar el DataFrame por la columna de fecha
            df_sorted = df.sort_values(by='Fecha_Hora')
            plt.plot(df_sorted['Fecha_Hora'], df_sorted[tipo_particula], label=tipo_particula, color=colores.get(tipo_particula, 'black'))
        else:
            print(f"La partícula '{tipo_particula}' no está presente en el DataFrame. No se graficará.")
    
    plt.xlabel('Fecha y Hora')
    plt.ylabel('Concentración (ug/m^3)')
    plt.title(f'Concentración de partículas ({estacion}) - {fecha_inicio.strftime("%d/%m/%Y")} - {fecha_fin.strftime("%d/%m/%Y")}')
    
    plt.legend()
    plt.grid(True)
    
    # Configuración de los marcadores en el eje x con formato personalizado
    plt.gca().xaxis.set_major_formatter(mdates.DateFormatter('0.00 %b %d %Y'))
    plt.gca().xaxis.set_major_locator(mdates.DayLocator(interval=1))
    plt.xticks(ha='center')
    
    # Guardar la imagen en un archivo con los días de inicio y fin en el nombre
    nombre_archivo = f'G_{estacion}_{fecha_inicio.strftime("%Y%m%d")}_{fecha_fin.strftime("%Y%m%d")}.png'
    archivo = os.path.join(dir_salida, nombre_archivo)
    plt.savefig(archivo)
    plt.close()  # Cerrar la figura para evitar que se muestre
    print(f"La imagen se ha guardado como '{nombre_archivo}'.")

def main(dir_entrada, dir_salida, tipos_particulas, num_dias, estacion):
    df = cargar_datos_directorio(dir_entrada, tipos_particulas, num_dias)
    
    # Si no hay datos disponibles, mostrar un mensaje y salir del programa
    if df.empty:
        print("No hay datos disponibles para graficar.")
        return
    
    # Obtener las fechas de inicio y fin del período
    fecha_fin = df['Fecha_Hora'].max().date()
    fecha_inicio = fecha_fin - datetime.timedelta(days=num_dias - 1)
    
    graficar_datos(df, tipos_particulas, estacion, dir_salida, fecha_inicio, fecha_fin)

if __name__ == '__main__':
    parser = argparse.ArgumentParser(description='Script para procesar y graficar datos de partículas.')
    parser.add_argument('--dir_entrada', type=str, help='Directorio que contiene los archivos CSV')
    parser.add_argument('--dir_salida', type=str, help='Directorio de salida de archivos PNG')
    parser.add_argument('--num_dias', type=int, help='Número de días de datos a graficar')
    parser.add_argument('--estacion', type=str, help='Nombre de la estación')
    parser.add_argument('--particulas', type=str, help='Selección de partículas a mostrar en el gráfico (ej. "ABCDEFGF")')
    args = parser.parse_args()
    
    dir_entrada = args.dir_entrada
    dir_salida = args.dir_salida
    num_dias = args.num_dias
    estacion = args.estacion

    tipos_particulas = []

    if args.particulas:
        for letra in args.particulas:
            if letra == 'A':
                tipos_particulas.append('Partículas Totales (ug/m^3)')
            elif letra == 'B':
                tipos_particulas.append('Partículas PM10 (ug/m^3)')
            elif letra == 'C':
                tipos_particulas.append('Partículas PM2.5 (ug/m^3)')
            elif letra == 'D':
                tipos_particulas.append('Partículas PM1 (ug/m^3)')
            elif letra == 'E':
                tipos_particulas.append('Prom. Partículas Totales (ug/m^3)')
            elif letra == 'F':
                tipos_particulas.append('Prom. Partículas PM10 (ug/m^3)')
            elif letra == 'G':
                tipos_particulas.append('Prom. Partículas PM2.5 (ug/m^3)')
            elif letra == 'H':
                tipos_particulas.append('Prom. Partículas PM1 (ug/m^3)')
    
    main(dir_entrada, dir_salida, tipos_particulas, num_dias, estacion)
