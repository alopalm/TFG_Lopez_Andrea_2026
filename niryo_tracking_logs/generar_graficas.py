import pandas as pd
import numpy as np
import matplotlib.pyplot as plt
import seaborn as sns

# --- CONFIGURACIÓN ---
# Cambia esto por el nombre de tu archivo CSV cuando lo tengas
archivo_csv = "tracking_log_NUEVO.csv" 

try:
    df = pd.read_csv(archivo_csv)
    
    print("\n" + "="*40)
    print("📊 RESULTADOS DEL ANÁLISIS DEL TFG 📊")
    print("="*40)

    # --- 1. CÁLCULO DE LATENCIAS ---
    if 'latency_udp_s' in df.columns and 'control_latency_s' in df.columns:
        df['latency_udp_ms'] = df['latency_udp_s'] * 1000
        df['control_latency_ms'] = df['control_latency_s'] * 1000
        
        print("\n⏱️  MÉTRICAS DE LATENCIA:")
        print(f"  - Latencia Red (Unity->ROS) Media: {df['latency_udp_ms'].mean():.2f} ms")
        print(f"  - Latencia Red Máxima:             {df['latency_udp_ms'].max():.2f} ms")
        print(f"  - Latencia Control (ROS->Niryo) Media: {df['control_latency_ms'].mean():.2f} ms")
        print(f"  - Latencia Control Máxima:         {df['control_latency_ms'].max():.2f} ms")
        print(f"  - Latencia Total Media Estimada:   {(df['latency_udp_ms'].mean() + df['control_latency_ms'].mean()):.2f} ms")
        
        # Gráfica de latencias
        plt.figure(figsize=(10, 5))
        plt.plot(df['t_rel'], df['latency_udp_ms'], label='Latencia Red (UDP)', alpha=0.8)
        plt.plot(df['t_rel'], df['control_latency_ms'], label='Latencia Control', alpha=0.8)
        plt.title('Evolución de las Latencias del Sistema')
        plt.xlabel('Tiempo de ejecución (s)')
        plt.ylabel('Latencia (ms)')
        plt.legend()
        plt.grid(True)
        plt.tight_layout()
        plt.savefig('grafica_latencias.png', dpi=300)
        print("\n📷 Gráfica de latencias guardada como 'grafica_latencias.png'")

    # --- 2. CÁLCULO DE ERROR CINEMÁTICO (CARTESIANO) ---
    if 'error_norm_raw' in df.columns:
        mae = df['error_norm_raw'].mean()
        rmse = np.sqrt((df['error_norm_raw'] ** 2).mean())
        max_error = df['error_norm_raw'].max()
        
        print("\n🎯 MÉTRICAS DE ERROR CINEMÁTICO CARTESIANO:")
        print(f"  - Error Absoluto Medio (MAE): {mae*100:.2f} cm")
        print(f"  - Raíz Error Cuadrático Medio (RMSE): {rmse*100:.2f} cm")
        print(f"  - Error Máximo Registrado: {max_error*100:.2f} cm")
        
        # Gráfica de error
        plt.figure(figsize=(10, 5))
        plt.plot(df['t_rel'], df['error_norm_raw'] * 100, label='Error de Seguimiento', color='red') # Multiplicamos por 100 para mostrar en cm
        plt.title('Error Cinemático Cartesiano (Tracking Error)')
        plt.xlabel('Tiempo de ejecución (s)')
        plt.ylabel('Error (cm)')
        plt.legend()
        plt.grid(True)
        plt.tight_layout()
        plt.savefig('grafica_error.png', dpi=300)
        print("📷 Gráfica de error guardada como 'grafica_error.png'")
        
    print("\n" + "="*40 + "\n")

except FileNotFoundError:
    print(f"❌ Error: No se encuentra el archivo '{archivo_csv}'. Asegúrate de que está en la misma carpeta.")
