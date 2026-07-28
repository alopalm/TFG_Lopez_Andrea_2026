import socket
import json
import time
from pyniryo import NiryoRobot, PoseObject

ROBOT_IP = "192.168.1.104"
UDP_IP = "0.0.0.0"
UDP_PORT = 5055

robot = None

USE_SAFETY_LIMITS = True
PRINT_EVERY_MESSAGE = True

def connect_robot():
    global robot
    robot = NiryoRobot(ROBOT_IP)
    print(f"Conectado con robot en {ROBOT_IP}")

    try:
        robot.calibrate_auto()
        print("Calibración OK")
    except Exception as e:
        print(f"Calibración omitida o no necesaria: {e}")

    try:
        robot.clear_collision_detected()
        print("Colisión limpiada")
    except Exception as e:
        print(f"No hizo falta limpiar colisión o no está disponible: {e}")

    time.sleep(1)

    try:
        print("Joints actuales:", robot.get_joints())
    except Exception as e:
        print(f"No se pudieron leer joints actuales: {e}")

    try:
        print("Pose actual:", robot.get_pose())
    except Exception as e:
        print(f"No se pudo leer pose actual: {e}")

def in_safe_range(x, y, z):
    if not USE_SAFETY_LIMITS:
        return True

    if not (0.05 <= x <= 0.35):
        print(f"[SEGURIDAD] X fuera de rango: {x}")
        return False

    if not (-0.25 <= y <= 0.25):
        print(f"[SEGURIDAD] Y fuera de rango: {y}")
        return False

    if not (0.02 <= z <= 0.35):
        print(f"[SEGURIDAD] Z fuera de rango: {z}")
        return False

    return True

def debug_robot_state():
    try:
        print("Joints actuales:", robot.get_joints())
    except Exception as e:
        print(f"No se pudieron leer joints actuales: {e}")

    try:
        print("Pose actual:", robot.get_pose())
    except Exception as e:
        print(f"No se pudo leer pose actual: {e}")

def handle_move_joints(msg):
    j1 = float(msg["j1"])
    j2 = float(msg["j2"])
    j3 = float(msg["j3"])
    j4 = float(msg["j4"])
    j5 = float(msg["j5"])
    j6 = float(msg["j6"])

    print(f"MOVE_JOINTS -> {j1}, {j2}, {j3}, {j4}, {j5}, {j6}")
    debug_robot_state()

    robot.move_joints(j1, j2, j3, j4, j5, j6)

    print("MOVE_JOINTS OK")
    debug_robot_state()

def handle_move_pose(msg):
    ux = float(msg["x"])
    uy = float(msg["y"])
    uz = float(msg["z"])

    roll = float(msg["roll"])
    pitch = float(msg["pitch"])
    yaw = float(msg["yaw"])

    nx = uz
    ny = ux
    nz = uy

    print("--------------------------------------------------")
    print(f"RECIBIDO DE UNITY: X:{ux: .4f}, Y:{uy: .4f}, Z:{uz: .4f}")
    print(f"PARA EL NIRYO   : X:{nx: .4f}, Y:{ny: .4f}, Z:{nz: .4f} (Metros)")
    print(f"ORIENTACION     : roll:{roll: .4f}, pitch:{pitch: .4f}, yaw:{yaw: .4f}")
    print("--------------------------------------------------")

    debug_robot_state()

    if not in_safe_range(nx, ny, nz):
        print("[BLOQUEADO] Pose descartada por límites de seguridad")
        return

    target_pose = PoseObject(nx, ny, nz, roll, pitch, yaw)
    print("Pose objetivo:", target_pose)

    robot.move(target_pose)

    print("MOVE POSE OK")
    debug_robot_state()

def handle_message(msg):
    cmd = msg.get("cmd")

    if cmd == "move_joints":
        handle_move_joints(msg)

    elif cmd == "move_pose":
        handle_move_pose(msg)

    elif cmd == "debug_state":
        print("DEBUG STATE solicitado")
        debug_robot_state()

    else:
        print(f"Comando desconocido: {cmd}")

def main():
    connect_robot()

    sock = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
    sock.bind((UDP_IP, UDP_PORT))

    print(f"Escuchando UDP en {UDP_IP}:{UDP_PORT}")

    try:
        while True:
            data, addr = sock.recvfrom(4096)
            text = data.decode("utf-8")

            if PRINT_EVERY_MESSAGE:
                print(f"Recibido desde {addr}: {text}")

            try:
                msg = json.loads(text)
                handle_message(msg)
            except Exception as e:
                print(f"ERROR procesando mensaje: {e}")

    finally:
        sock.close()
        if robot is not None:
            robot.close_connection()
            print("Conexión cerrada")

if __name__ == "__main__":
    main()
