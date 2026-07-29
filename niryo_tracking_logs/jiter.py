import pandas as pd
import matplotlib.pyplot as plt

# ==========================================
# CONFIGURACIÓN
# Cambia esto por el nombre de tu CSV NUEVO (el que sí tiene latencia)
ARCHIVO_CSV = "tracking_log_NUEVO.csv" 
# ==========================================

def calcular_jitter():
    try:
        # 1. Leer el archivo CSV
        df = pd.read_csv(ARCHIVO_CSV)
        
        # 2. Comprobar si existen las columnas de latencia
        if 'latency_udp_s' not in df.columns:
            print(f"❌ Error: El archivo {ARCHIVO_CSV} no contiene la columna 'latency_udp_s'.")
            print("Asegúrate de usar un log reciente generado con tu nuevo código.")
            return

        # 3. Convertir a milisegundos para que sea más fácil de leer
        df['latency_udp_ms'] = df['latency_udp_s'] * 1000

        # --- CÁLCULOS ESTADÍSTICOS ---
        
        # Latencia media
        latencia_media = df['latency_udp_ms'].mean()
        
        # Jitter Método 1: Desviación Estándar (Standard Deviation)
        jitter_std = df['latency_udp_ms'].std()
        
        # Jitter Método 2: Diferencia Absoluta Media (Mean Absolute Difference)
        # Calcula la diferencia entre cada paquete consecutivo y saca la media
        jitter_mad = df['latency_udp_ms'].diff().abs().mean()
        
        # Picos de latencia
        latencia_max = df['latency_udp_ms'].max()
        latencia_min = df['latency_udp_ms'].min()

        # --- MOSTRAR RESULTADOS ---
        print("\n" + "="*50)
        print(" 📡 RESULTADOS DE LATENCIA Y JITTER (Red UDP)")
        print("="*50)
        print(f"📄 Archivo analizado: {ARCHIVO_CSV}")
        print(f"📦 Total de paquetes evaluados: {len(df)}")
        print("-" * 50)
        print(f"⏱️  Latencia Media:       {latencia_media:.2f} ms")
        print(f"📉 Latencia Mínima:      {latencia_min:.2f} ms")
        print(f"📈 Latencia Máxima:      {latencia_max:.2f} ms")
        print("-" * 50)
        print(f"🎯 JITTER (Desviación Estándar): {jitter_std:.2f} ms")
        print(f"🎯 JITTER (Diferencia Media):    {jitter_mad:.2f} ms")
        print("="*50 + "\n")

        # --- GRÁFICA PARA EL TFG ---
        # Vamos a graficar la variación de la latencia respecto a la media
        plt.figure(figsize=(10, 5))
        
        plt.plot(df.index, df['latency_udp_ms'], label='Latencia por paquete', color='blue', alpha=0.6)
        plt.axhline(latencia_media, color='red', linestyle='--', label=f'Media ({latencia_media:.2f} ms)')
        
        plt.title('Variabilidad de la Latencia (Jitter) de Unity a ROS')
        plt.xlabel('Número de Paquete (Secuencia)')
        plt.ylabel('Latencia UDP (milisegundos)')
        plt.legend()
        plt.grid(True, linestyle=':', alpha=0.7)
        plt.tight_layout()
        
        # Guardar imagen
        plt.savefig('grafica_jitter_tfg.png', dpi=300)
        print("📸 Se ha generado y guardado la gráfica: 'grafica_jitter_tfg.png'")
        
        plt.show()

    except FileNotFoundError:
        print(f"❌ Error: No se encuentra el archivo '{ARCHIVO_CSV}'.")
    except Exception as e:
        print(f"❌ Ha ocurrido un error inesperado: {e}")

if __name__ == "__main__":
    calcular_jitter()
