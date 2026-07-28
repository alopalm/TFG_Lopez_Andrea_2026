from pyniryo import NiryoRobot
import time

ROBOT_IP = "192.168.1.104"

robot = NiryoRobot(ROBOT_IP)

try:
    print("Conectado")

    # Calibración
    try:
        robot.calibrate_auto()
        print("Calibración OK")
    except Exception as e:
        print("Calibración omitida o no necesaria:", e)

    # Limpiar errores de colisión
    try:
        robot.clear_collision_detected()
        print("Colisión limpiada")
    except Exception as e:
        print("Error al limpiar colisión:", e)

    time.sleep(1)

    # --- CAMBIO A MOVE_POSE ---
    # Coordenadas: x, y, z, roll, pitch, yaw
    # x, y, z en metros. roll, pitch, yaw en radianes.
    # Ejemplo de una pose segura (ajusta según tu espacio):
    print("Moviendo a pose segura en el espacio...")
    
    # x=0.2 (adelante), y=0.0 (centro), z=0.2 (altura)
    # roll=0, pitch=0.5, yaw=0 (mirando un poco hacia abajo)
    robot.move_pose(0.2, 0.0, 0.2, 0.0, 0.5, 0.0)

    print("PASO 1 OK (Movimiento por Pose)")

except Exception as e:
    print(f"Error durante la ejecución: {e}")

finally:
    robot.close_connection()
    print("Conexión cerrada")
