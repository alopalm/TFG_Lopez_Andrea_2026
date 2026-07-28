from pyniryo import NiryoRobot
import time

ROBOT_IP = "192.168.1.104"

robot = NiryoRobot(ROBOT_IP)

try:
    print("Conectado")

    try:
        robot.calibrate_auto()
        print("Calibración OK")
    except Exception as e:
        print("Calibración omitida o no necesaria:", e)

    try:
        robot.clear_collision_detected()
        print("Colisión limpiada")
    except Exception as e:
        print("No hizo falta limpiar colisión o no está disponible:", e)

    time.sleep(1)

    print("Moviendo a pose fija segura...")
    robot.move_joints(0.0, 0.2, -0.4, 0.0, 0.0, 0.3)

    print("PASO 1 OK")

finally:
    robot.close_connection()
    print("Conexión cerrada")
