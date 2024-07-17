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
def cargar_datos_directorio(dir_entrada, tipos_particulas):
    frames = []
    for archivo in os.listdir(dir_entrada):
        if archivo.endswith(".csv"):
            # Extraer la fecha del nombre del archivo usando expresiones regulares
            fecha_match = re.search(r'(\d{4}-\d{2}-\d{2})', archivo)
            if fecha_match:
                fecha_archivo = datetime.datetime.strptime(fecha_match.group(0), '%Y-%m-%d').date()
            else:
                print(f"No se pudo encontrar la fecha en el nombre del archivo '{archivo}'. Saltando este archivo.")
                continue
                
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
def graficar_datos(df, tipos_particulas, desde, hasta, estacion, dir_salida):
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
            plt.plot(df['Fecha_Hora'], df[tipo_particula], label=tipo_particula, color=colores.get(tipo_particula, 'black'))
        else:
            print(f"La partícula '{tipo_particula}' no está presente en el DataFrame. No se graficará.")
    
    plt.xlabel('Fecha y Hora')
    plt.ylabel('Concentración (ug/m^3)')
    plt.title(f'Concentración de partículas ({desde.strftime("%Y/%m/%d %H:%M:%S")} - {hasta.strftime("%Y/%m/%d %H:%M:%S")}) - ({estacion})')
    
    plt.legend()
    plt.grid(True)
    
    # Configuración de los marcadores en el eje x con formato personalizado
    plt.gca().xaxis.set_major_formatter(mdates.DateFormatter('0.00 %b %d %Y'))
    plt.gca().xaxis.set_major_locator(mdates.DayLocator(interval=1))
    plt.xticks(ha='center')
    # Guardar la imagen en un archivo
    nombredesde = desde.strftime("%Y/%m/%d %H:%M:%S").replace("/","").replace(" ", "-").replace(":", "")
    nombrehasta = desde.strftime("%Y/%m/%d %H:%M:%S").replace("/","").replace(" ", "-").replace(":", "")
    nombre_archivo =  f'G_{nombredesde}_{nombrehasta}_{estacion}.png'
    archivo = os.path.join(dir_salida, nombre_archivo)
    plt.savefig(archivo)
    plt.close()  # Cerrar la figura para evitar que se muestre
    print(f"La imagen se ha guardado como '{nombre_archivo}'.")
    
    #plt.show()
  


def main(dir_entrada, dir_salida, tipos_particulas, fecha_desde, hora_desde, fecha_hasta, hora_hasta, estacion):
    desde_str = f"{fecha_desde} {hora_desde}"
    hasta_str = f"{fecha_hasta} {hora_hasta}"
    
    desde = datetime.datetime.strptime(desde_str, '%d-%m-%Y %H:%M:%S')
    hasta = datetime.datetime.strptime(hasta_str, '%d-%m-%Y %H:%M:%S')
    df = cargar_datos_directorio(dir_entrada, tipos_particulas)
    
    # Filtrar el DataFrame según el rango de fechas especificado
    df = df[(df['Fecha_Hora'] >= desde) & (df['Fecha_Hora'] <= hasta)]
    
    # Si no hay datos dentro del rango especificado, mostrar un mensaje y salir del programa
    if df.empty:
        print("No hay datos disponibles para el rango de fechas y horas especificado.")
        return
    
    # Ordenar el DataFrame por fecha
    df = df.sort_values(by='Fecha_Hora')
    
    # Graficar los datos
    graficar_datos(df, tipos_particulas, desde, hasta, estacion, dir_salida)
    

if __name__ == '__main__':
    parser = argparse.ArgumentParser(description='Script para procesar y graficar datos de partículas.')
    parser.add_argument('--dir_entrada', type=str, help='Directorio que contiene los archivos CSV')
    parser.add_argument('--dir_salida', type=str, help='Directorio de salida de archivos PNG')
    parser.add_argument('--fecha_desde', type=str, help='Fecha de inicio en formato dd-MM-yyyy')
    parser.add_argument('--hora_desde', type=str, help='Hora de inicio en formato hh:mm:ss')
    parser.add_argument('--fecha_hasta', type=str, help='Fecha de fin en formato dd-MM-yyyy')
    parser.add_argument('--hora_hasta', type=str, help='Hora de fin en formato hh:mm:ss')
    parser.add_argument('--estacion', type=str, help='Nombre de la estación')
    args = parser.parse_args()
    
    dir_entrada = args.dir_entrada
    dir_salida = args.dir_salida
    fecha_desde = args.fecha_desde
    hora_desde = args.hora_desde
    fecha_hasta = args.fecha_hasta
    hora_hasta = args.hora_hasta
    estacion = args.estacion
    
    tipos_particulas = [
        'Partículas Totales (ug/m^3)', 
        'Partículas PM10 (ug/m^3)', 
        'Partículas PM2.5 (ug/m^3)', 
        'Partículas PM1 (ug/m^3)'
    ]
    
    main(dir_entrada, dir_salida, tipos_particulas, fecha_desde, hora_desde, fecha_hasta, hora_hasta, estacion)