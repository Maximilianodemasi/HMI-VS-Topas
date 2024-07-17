import os
import re
import pandas as pd
import matplotlib.pyplot as plt
import matplotlib.dates as mdates
import datetime
import argparse

# Función para cargar los datos desde los archivos CSV en un directorio
def cargar_datos_directorio(dir_entrada, tipos_particulas, num_horas):
    frames = []
    archivos_csv = [f for f in os.listdir(dir_entrada) if f.endswith('.csv')]
    archivos_csv.sort(reverse=True)  # Ordenar archivos por fecha descendente
    
    horas_restantes = num_horas * 60  # Convertir horas a minutos
    
    for archivo in archivos_csv:
        if horas_restantes <= 0:
            break
        
        df = pd.read_csv(os.path.join(dir_entrada, archivo), sep=';')
        
        # Verificar qué partículas están presentes en el encabezado del archivo
        presentes = [col for col in tipos_particulas if col in df.columns]
        
        # Convertir las columnas de fecha y hora a un solo datetime
        df['Fecha_Hora'] = pd.to_datetime(df['Fecha (DD/MM/AAAA)'] + ' ' + df['Hora (HH:MM:SS)'], format='%d/%m/%Y %H:%M:%S')
        
        # Si al menos una partícula está presente, agregar el DataFrame al marco
        if presentes:
            frames.append(df)
            
            # Calcular las horas restantes
            delta_tiempo = df['Fecha_Hora'].iloc[-1] - df['Fecha_Hora'].iloc[0]
            horas_restantes -= delta_tiempo.total_seconds() / 60  # Convertir a minutos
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
    plt.title(f'Concentración de partículas ({estacion}) - {fecha_inicio.strftime("%d/%m/%Y %H:%M:%S")} - {fecha_fin.strftime("%d/%m/%Y %H:%M:%S")}')
    
    plt.legend()
    plt.grid(True)
    
    # Configuración de los marcadores en el eje x con formato personalizado
    plt.gca().xaxis.set_major_formatter(mdates.DateFormatter('%d - %H:%M:%S'))
    plt.gca().xaxis.set_major_locator(mdates.HourLocator(interval=5))  # Marcar cada 5 horas
    plt.xticks(ha='center')
    
    # Guardar la imagen en un archivo con los días de inicio y fin en el nombre
    nombre_archivo = f'G_{estacion}_{fecha_inicio.strftime("%Y%m%d%H%M%S")}_{fecha_fin.strftime("%Y%m%d%H%M%S")}.png'
    archivo = os.path.join(dir_salida, nombre_archivo)
    plt.savefig(archivo)
    plt.close()  # Cerrar la figura para evitar que se muestre
    print(f"La imagen se ha guardado como '{nombre_archivo}'.")

def main(dir_entrada, dir_salida, tipos_particulas, num_horas, estacion):
    df = cargar_datos_directorio(dir_entrada, tipos_particulas, num_horas)
    
    # Si no hay datos disponibles, mostrar un mensaje y salir del programa
    if df.empty:
        print("No hay datos disponibles para graficar.")
        return
    
    # Obtener las fechas de inicio y fin del período
    fecha_fin = df['Fecha_Hora'].max()
    fecha_inicio = fecha_fin - datetime.timedelta(hours=num_horas - 1)
    
    graficar_datos(df, tipos_particulas, estacion, dir_salida, fecha_inicio, fecha_fin)

if __name__ == '__main__':
    parser = argparse.ArgumentParser(description='Script para procesar y graficar datos de partículas.')
    parser.add_argument('--dir_entrada', type=str, help='Directorio que contiene los archivos CSV')
    parser.add_argument('--dir_salida', type=str, help='Directorio de salida de archivos PNG')
    parser.add_argument('--num_horas', type=int, help='Número de horas de datos a graficar')
    parser.add_argument('--estacion', type=str, help='Nombre de la estación')
    parser.add_argument('--particulas', type=str, help='Selección de partículas a mostrar en el gráfico (ej. "ABCDEFGF")')
    args = parser.parse_args()
    
    dir_entrada = args.dir_entrada
    dir_salida = args.dir_salida
    num_horas = args.num_horas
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

    main(dir_entrada, dir_salida, tipos_particulas, num_horas, estacion)

